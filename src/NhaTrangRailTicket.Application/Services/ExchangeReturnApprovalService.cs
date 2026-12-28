using System.Data;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class ExchangeReturnApprovalService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    TicketPaymentRecorder paymentRecorder,
    SeatStateNotifier notifier,
    TimeProvider timeProvider)
{
    private const int MaxRejectionReasonLength = 200;

    public async Task<ExchangeReturnApproval> ApproveAsync(string recordId, CancellationToken cancellationToken = default)
    {
        var supervisor = await currentEmployee.RequireRoleAsync(VaiTro.TrucBan);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var pending = await PendingExchangeReturn.LockAsync(context, recordId, cancellationToken);
        var (shift, record, locked) = pending;
        if (pending.OldTicket.TrangThaiVe != TrangThaiVe.DaIn)
        {
            throw new BusinessRuleException(BusinessError.TicketNotExchangeable, "Vé cũ không còn ở trạng thái đã in.");
        }

        var now = timeProvider.GetUtcNowInSeconds();
        var previousData = Snapshot(record);
        var receipt = record.LoaiYeuCau == LoaiYeuCau.DoiVe
            ? await SellNewTicketAsync(context, pending, now, cancellationToken)
            : null;
        var newCash = receipt?.PhuongThucTT == PhuongThucTT.TienMat ? receipt.SoTienThanhToan : 0;
        await EnsureEnoughCashAsync(context, shift, record.SoTienHoanTra, newCash, cancellationToken);

        pending.OldTicket.TrangThaiVe = TrangThaiVe.DaHuy;
        locked.SeatOf(pending.OldTicket).Free();
        record.TrangThaiPheDuyet = record.LoaiYeuCau == LoaiYeuCau.DoiVe ? TrangThaiPheDuyet.DaDoiVe : TrangThaiPheDuyet.DaHoanTien;
        context.NhatKyHeThong.Add(AuditLog.Create(
            AuditLog.ExchangeReturnApproved,
            recordId,
            supervisor.MaNhanVien,
            now,
            previousData,
            Snapshot(record)));

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        notifier.Publish(locked.Seats.Values);

        return new ExchangeReturnApproval(recordId, record.SoTienHoanTra, receipt);
    }

    public async Task RejectAsync(string recordId, string reason, CancellationToken cancellationToken = default)
    {
        var supervisor = await currentEmployee.RequireRoleAsync(VaiTro.TrucBan);
        var trimmedReason = reason.Trim();
        if (trimmedReason.Length is 0 or > MaxRejectionReasonLength)
        {
            throw new ArgumentException($"Lý do từ chối phải có từ 1 đến {MaxRejectionReasonLength} ký tự.", nameof(reason));
        }

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var pending = await PendingExchangeReturn.LockAsync(context, recordId, cancellationToken);
        context.NhatKyHeThong.Add(AuditLog.Create(
            AuditLog.ExchangeReturnRejected,
            recordId,
            supervisor.MaNhanVien,
            timeProvider.GetUtcNowInSeconds(),
            Snapshot(pending.Record),
            new { LyDoTuChoi = trimmedReason }));
        pending.ReleaseNewTicket();
        context.BienBanDoiTra.Remove(pending.Record);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        notifier.Publish(pending.Locked.Seats.Values);
    }

    private async Task<PaymentReceipt> SellNewTicketAsync(
        IAppDbContext context,
        PendingExchangeReturn pending,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var newTicket = await pending.RequireSellableNewTicketAsync(context, now, cancellationToken);
        var confirmation = await FindPaymentConfirmationAsync(context, pending.Record.MaBienBan, cancellationToken);
        if (confirmation?.MaVeMoi != newTicket.MaVe)
        {
            throw new BusinessRuleException(BusinessError.ExchangePaymentNotConfirmed, "Nhân viên bán vé chưa xác nhận cách thu tiền vé mới.");
        }

        return await paymentRecorder.RecordAsync(
            context,
            pending.Shift,
            [newTicket],
            [pending.Locked.SeatOf(newTicket)],
            confirmation.PhuongThucTT,
            confirmation.MaThamChieuNH,
            now,
            cancellationToken);
    }

    private static async Task<ExchangePaymentConfirmation?> FindPaymentConfirmationAsync(
        IAppDbContext context,
        string recordId,
        CancellationToken cancellationToken)
    {
        var latestConfirmation = await context.NhatKyHeThong
            .Where(entry => entry.HanhDong == AuditLog.ExchangePaymentConfirmed
                && entry.TenBang == AuditLog.ExchangeReturnTable
                && entry.KhoaBanGhi == recordId)
            .OrderByDescending(entry => entry.Id)
            .Select(entry => entry.DuLieuMoi)
            .FirstOrDefaultAsync(cancellationToken);

        return AuditLog.Read<ExchangePaymentConfirmation>(latestConfirmation);
    }

    private static async Task EnsureEnoughCashAsync(
        IAppDbContext context,
        CaTruc shift,
        decimal refund,
        decimal newCash,
        CancellationToken cancellationToken)
    {
        var collectedCash = await context.GiaoDichThanhToan
            .Where(payment => payment.MaCaTruc == shift.MaCaTruc && payment.PhuongThucTT == PhuongThucTT.TienMat)
            .SumAsync(payment => payment.SoTienThanhToan, cancellationToken);
        var refundedCash = await context.BienBanDoiTra
            .Where(record => record.MaNhanVien == shift.MaNV_BanVe
                && record.ThoiGianYeuCau >= shift.GioBatDau
                && record.TrangThaiPheDuyet != TrangThaiPheDuyet.ChoDuyet)
            .SumAsync(record => record.SoTienHoanTra, cancellationToken);
        if (collectedCash + newCash - refundedCash < refund)
        {
            throw new BusinessRuleException(BusinessError.NotEnoughCash, "Tiền mặt còn lại trong ca không đủ để hoàn cho khách.");
        }
    }

    private static object Snapshot(BienBanDoiTra record) => new
    {
        record.MaBienBan,
        record.MaNhanVien,
        record.MaVe,
        record.MaVeMoi,
        record.LoaiYeuCau,
        record.ThoiGianYeuCau,
        record.LyDo,
        record.TyLeKhauTru,
        record.SoTienKhauTru,
        record.SoTienHoanTra,
        record.TrangThaiPheDuyet
    };
}
