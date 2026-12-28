using System.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class TicketExchangeReturnService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    IValidator<ExchangeReturnRequest> validator,
    IPaymentGateway paymentGateway,
    TicketPaymentRecorder paymentRecorder,
    SeatStateNotifier notifier,
    TimeProvider timeProvider)
{
    public async Task<ExchangeReturnSummary> SubmitAsync(ExchangeReturnRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        validator.ValidateAndThrow(request);

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await context.LockOpenShiftAsync(employee.MaNhanVien, cancellationToken);
        var locked = await LockedTickets.LoadAsync(context, [request.MaVe, request.MaVeMoi], cancellationToken);
        var now = timeProvider.GetUtcNowInSeconds();
        var oldTicket = await RequireEligibleTicketAsync(context, locked, request.MaVe, cancellationToken);
        await EnsureTripHasNotDepartedAsync(context, oldTicket, now, cancellationToken);
        var newTicket = request.MaVeMoi is null
            ? null
            : await RequireHeldNewTicketAsync(context, locked, request.MaVeMoi, employee.MaNhanVien, now, cancellationToken);

        var deduction = QuyTacBienBan.TinhTienKhauTru(oldTicket.ThanhTien, request.TyLeKhauTru);
        var record = new BienBanDoiTra
        {
            MaBienBan = RecordId.Create("BB"),
            MaNhanVien = employee.MaNhanVien,
            MaVe = request.MaVe,
            MaVeMoi = request.MaVeMoi,
            LoaiYeuCau = request.LoaiYeuCau,
            ThoiGianYeuCau = now,
            LyDo = request.LyDo,
            TyLeKhauTru = request.TyLeKhauTru,
            SoTienKhauTru = deduction,
            SoTienHoanTra = oldTicket.ThanhTien - deduction,
            TrangThaiPheDuyet = TrangThaiPheDuyet.ChoDuyet
        };
        context.BienBanDoiTra.Add(record);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Summarize(record, newTicket);
    }

    public async Task<ExchangeReturnSummary> ReplaceNewTicketAsync(
        string recordId,
        string newTicketId,
        CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var pending = await PendingExchangeReturn.LockAsync(context, recordId, cancellationToken, newTicketId);
        EnsureOwnExchange(pending, employee.MaNhanVien);
        var newTicket = await RequireHeldNewTicketAsync(
            context,
            pending.Locked,
            newTicketId,
            employee.MaNhanVien,
            timeProvider.GetUtcNowInSeconds(),
            cancellationToken);
        pending.ReleaseNewTicket();
        pending.Record.MaVeMoi = newTicketId;

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        notifier.Publish(pending.Locked.Seats.Values);

        return Summarize(pending.Record, newTicket);
    }

    public async Task<BankTransferRequest> CreateTransferRequestAsync(string recordId, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
        var pending = await PendingExchangeReturn.LockAsync(context, recordId, cancellationToken);
        var newTicket = RequireOwnHeldExchange(pending, employee.MaNhanVien);

        return await paymentGateway.CreateTransferRequestAsync(newTicket.ThanhTien, cancellationToken);
    }

    public async Task ConfirmPaymentAsync(
        string recordId,
        PhuongThucTT method,
        string? reference = null,
        CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var pending = await PendingExchangeReturn.LockAsync(context, recordId, cancellationToken);
        var newTicket = RequireOwnHeldExchange(pending, employee.MaNhanVien);
        await paymentRecorder.EnsurePaymentMethodIsUsableAsync(context, method, reference, newTicket.ThanhTien, cancellationToken);
        context.NhatKyHeThong.Add(AuditLog.Create(
            AuditLog.ExchangePaymentConfirmed,
            recordId,
            employee.MaNhanVien,
            timeProvider.GetUtcNowInSeconds(),
            newData: new ExchangePaymentConfirmation(newTicket.MaVe, method, reference)));

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task<VeTau> RequireEligibleTicketAsync(
        IAppDbContext context,
        LockedTickets locked,
        string ticketId,
        CancellationToken cancellationToken)
    {
        var ticket = locked.Find(ticketId);
        var hasRecord = await context.BienBanDoiTra.AnyAsync(record => record.MaVe == ticketId, cancellationToken);

        return ticket is not null && QuyTacBienBan.CoTheLap(ticket.TrangThaiVe, hasRecord)
            ? ticket
            : throw new BusinessRuleException(BusinessError.TicketNotExchangeable, "Chỉ lập được một biên bản cho vé đã in và chưa có biên bản nào.");
    }

    private static async Task EnsureTripHasNotDepartedAsync(
        IAppDbContext context,
        VeTau ticket,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var trip = await context.ChuyenTau.SingleAsync(candidate => candidate.MaChuyenTau == ticket.MaChuyenTau, cancellationToken);
        if (QuyTacChuyenTau.DaKhoiHanh(trip, TimeProviderExtensions.ToVietnamTime(now)))
        {
            throw new BusinessRuleException(BusinessError.TripAlreadyDeparted, "Tàu đã khởi hành nên không đổi hoặc trả vé này được nữa.");
        }
    }

    private static async Task<VeTau> RequireHeldNewTicketAsync(
        IAppDbContext context,
        LockedTickets locked,
        string ticketId,
        string employeeId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        if (locked.Find(ticketId) is not { TrangThaiVe: TrangThaiVe.GiuTam } ticket
            || ticket.MaNhanVien != employeeId
            || await context.AnyPendingExchangeAsync([ticketId], cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.NewTicketNotUsable, "Vé mới phải là vé giữ tạm do bạn lập và chưa gắn vào biên bản khác.");
        }

        locked.SeatOf(ticket).EnsureStillHeld(now);
        TicketPaymentRecorder.CalculateTotal([ticket]);

        return ticket;
    }

    private VeTau RequireOwnHeldExchange(PendingExchangeReturn pending, string employeeId)
    {
        EnsureOwnExchange(pending, employeeId);

        return pending.RequireHeldNewTicket(timeProvider.GetUtcNowInSeconds());
    }

    private static void EnsureOwnExchange(PendingExchangeReturn pending, string employeeId)
    {
        if (pending.Record.MaNhanVien != employeeId || pending.Record.LoaiYeuCau != LoaiYeuCau.DoiVe)
        {
            throw new BusinessRuleException(BusinessError.ExchangeReturnNotPending, "Chỉ xử lý được biên bản đổi vé do bạn lập.");
        }
    }

    private static ExchangeReturnSummary Summarize(BienBanDoiTra record, VeTau? newTicket) =>
        new(record.MaBienBan, record.LoaiYeuCau, record.SoTienKhauTru, record.SoTienHoanTra, newTicket?.ThanhTien);
}
