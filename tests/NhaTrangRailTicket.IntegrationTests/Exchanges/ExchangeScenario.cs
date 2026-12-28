using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;

namespace NhaTrangRailTicket.IntegrationTests.Exchanges;

internal static class ExchangeScenario
{
    public static async Task<string> SellTicketAsync(
        this SeatTestContext seats,
        int seat,
        PhuongThucTT method = PhuongThucTT.TienMat,
        string policy = SalesScenario.FullFare)
    {
        var tickets = await seats.HoldAndIssueAsync((seat, policy));
        await seats.PayAsync(tickets, method);
        return tickets[0].MaVe;
    }

    public static async Task<string> IssueHeldTicketAsync(this SeatTestContext seats, int seat, string policy = SalesScenario.FullFare) =>
        (await seats.HoldAndIssueAsync((seat, policy)))[0].MaVe;

    public static Task<ExchangeReturnSummary> SubmitAsync(this SeatTestContext seats, string ticketId, decimal rate = 10, string? newTicketId = null) =>
        seats.UseAsync((TicketExchangeReturnService service) =>
            service.SubmitAsync(new ExchangeReturnRequest(ticketId, rate, "Khách đổi kế hoạch", newTicketId)));

    public static Task<ExchangeReturnSummary> ReplaceNewTicketAsync(this SeatTestContext seats, string recordId, string newTicketId) =>
        seats.UseAsync((TicketExchangeReturnService service) => service.ReplaceNewTicketAsync(recordId, newTicketId));

    public static Task<BankTransferRequest> RequestExchangeTransferAsync(this SeatTestContext seats, string recordId) =>
        seats.UseAsync((TicketExchangeReturnService service) => service.CreateTransferRequestAsync(recordId));

    public static Task ConfirmPaymentAsync(
        this SeatTestContext seats,
        string recordId,
        PhuongThucTT method = PhuongThucTT.TienMat,
        string? reference = null) =>
        seats.UseAsync(async (TicketExchangeReturnService service) =>
        {
            await service.ConfirmPaymentAsync(recordId, method, reference);
            return true;
        });

    public static Task<ExchangeReturnApproval> ApproveAsync(this SeatTestContext seats, string recordId)
    {
        seats.Employee.SignInAsSupervisor();
        return seats.UseAsync((ExchangeReturnApprovalService service) => service.ApproveAsync(recordId));
    }

    public static Task RejectAsync(this SeatTestContext seats, string recordId, string reason = "Thiếu giấy tờ")
    {
        seats.Employee.SignInAsSupervisor();
        return seats.UseAsync(async (ExchangeReturnApprovalService service) =>
        {
            await service.RejectAsync(recordId, reason);
            return true;
        });
    }

    public static async Task ScheduleDepartureAsync(this SeatTestContext seats, DateOnly date, TimeOnly time)
    {
        await using var context = seats.CreateDbContext();
        await context.ChuyenTau
            .Where(trip => trip.MaChuyenTau == "SE2")
            .ExecuteUpdateAsync(update => update
                .SetProperty(trip => trip.NgayKhoiHanh, date)
                .SetProperty(trip => trip.GioXuatPhat, time));
    }

    public static async Task<VeTau> ReadTicketAsync(this SeatTestContext seats, string ticketId)
    {
        await using var context = seats.CreateDbContext();
        return await context.VeTau.AsNoTracking().SingleAsync(ticket => ticket.MaVe == ticketId);
    }

    public static async Task<BienBanDoiTra?> FindRecordAsync(this SeatTestContext seats, string recordId)
    {
        await using var context = seats.CreateDbContext();
        return await context.BienBanDoiTra.AsNoTracking().SingleOrDefaultAsync(record => record.MaBienBan == recordId);
    }

    public static async Task<List<GiaoDichThanhToan>> ReadPaymentsAsync(this SeatTestContext seats)
    {
        await using var context = seats.CreateDbContext();
        return await context.GiaoDichThanhToan.AsNoTracking().ToListAsync();
    }

    public static async Task<List<NhatKyHeThong>> ReadAuditLogAsync(this SeatTestContext seats, string recordId)
    {
        await using var context = seats.CreateDbContext();
        return await context.NhatKyHeThong.AsNoTracking()
            .Where(entry => entry.KhoaBanGhi == recordId)
            .OrderBy(entry => entry.Id)
            .ToListAsync();
    }

    public static async Task<BusinessError?[]> RunTogetherAsync(params Func<Task>[] actions) =>
        await Task.WhenAll(actions.Select(action => Task.Run(async () =>
        {
            try
            {
                await action();
                return (BusinessError?)null;
            }
            catch (BusinessRuleException exception)
            {
                return exception.Error;
            }
        })));
}
