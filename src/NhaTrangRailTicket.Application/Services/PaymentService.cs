using System.Data;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class PaymentService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    IPaymentGateway paymentGateway,
    TicketPaymentRecorder paymentRecorder,
    SeatStateNotifier notifier,
    TimeProvider timeProvider)
{
    public async Task<BankTransferRequest> CreateTransferRequestAsync(
        IReadOnlyCollection<string> ticketIds,
        CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var tickets = await FindPayableTicketsAsync(
            context,
            ticketIds,
            employee.MaNhanVien,
            timeProvider.GetUtcNowInSeconds(),
            cancellationToken);

        return await paymentGateway.CreateTransferRequestAsync(TicketPaymentRecorder.CalculateTotal(tickets), cancellationToken);
    }

    public async Task<PaymentReceipt> PayAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var shift = await context.LockOpenShiftAsync(employee.MaNhanVien, cancellationToken);
        var locked = await LockedTickets.LoadAsync(context, request.TicketIds, cancellationToken);
        var now = timeProvider.GetUtcNowInSeconds();
        var tickets = await FindPayableTicketsAsync(context, request.TicketIds, employee.MaNhanVien, now, cancellationToken);
        foreach (var seat in locked.Seats.Values)
        {
            seat.EnsureStillHeld(now);
        }

        await paymentRecorder.EnsurePaymentMethodIsUsableAsync(
            context,
            request.PhuongThucTT,
            request.MaThamChieuNH,
            TicketPaymentRecorder.CalculateTotal(tickets),
            cancellationToken);
        var receipt = await paymentRecorder.RecordAsync(
            context,
            shift,
            tickets,
            locked.Seats.Values,
            request.PhuongThucTT,
            request.MaThamChieuNH,
            now,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        notifier.Publish(locked.Seats.Values);

        return receipt;
    }

    private static async Task<List<VeTau>> FindPayableTicketsAsync(
        IAppDbContext context,
        IReadOnlyCollection<string> ticketIds,
        string employeeId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var requestedIds = ticketIds.Distinct().ToArray();
        if (requestedIds.Length == 0)
        {
            throw new ArgumentException("Phải chọn ít nhất một vé.", nameof(ticketIds));
        }

        var tickets = await context.VeTau
            .Where(ticket => requestedIds.Contains(ticket.MaVe)
                && ticket.MaNhanVien == employeeId
                && ticket.TrangThaiVe == TrangThaiVe.GiuTam)
            .ToListAsync(cancellationToken);
        if (tickets.Count != requestedIds.Length)
        {
            throw new BusinessRuleException(BusinessError.TicketNotPayable, "Có vé không còn ở trạng thái giữ tạm hoặc không do bạn lập.");
        }

        if (await context.AnyPendingExchangeAsync(requestedIds, cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.TicketNotPayable, "Có vé mới của biên bản đổi vé, vé này được thu tiền khi Trực ban duyệt.");
        }

        await context.EnsureTicketsCanBeSoldAsync(tickets, now, cancellationToken);

        return tickets;
    }
}
