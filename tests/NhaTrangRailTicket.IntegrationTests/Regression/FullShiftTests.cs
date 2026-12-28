using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Regression;

public class FullShiftTests
{
    [SqlServerFact]
    public async Task Whole_shift_from_contested_seat_to_closing_keeps_seats_tickets_and_money_consistent()
    {
        await using var seats = await CreateAsync();
        var shiftId = await seats.UseAsync((ShiftService service) => service.OpenAsync(new OpenShiftRequest("Ca sáng")));

        var groupTickets = await SellContestedSeatsByQrAsync(seats);
        var returnedTicket = await seats.SellTicketAsync(3);
        var exchangedTicket = await seats.SellTicketAsync(4);

        await seats.ApproveAsync((await seats.SubmitAsync(returnedTicket, rate: 10)).MaBienBan);
        seats.Employee.SignInAsSeller();
        var resoldTicket = await seats.SellTicketAsync(3, PhuongThucTT.POS);

        var newTicket = await seats.IssueHeldTicketAsync(5, StudentFare);
        var exchange = await seats.SubmitAsync(exchangedTicket, rate: 20, newTicket);
        await seats.ConfirmPaymentAsync(exchange.MaBienBan);
        await seats.ApproveAsync(exchange.MaBienBan);

        seats.Employee.SignInAsSeller();
        await seats.RejectAsync((await seats.SubmitAsync(groupTickets[0].MaVe)).MaBienBan);

        seats.Employee.SignInAsSeller();
        string[] validTickets = [.. groupTickets.Select(ticket => ticket.MaVe), resoldTicket, newTicket];
        Assert.NotEmpty(await PrintAsync(seats, validTickets));
        await CatchBusinessErrorAsync(() => PrintAsync(seats, returnedTicket));
        await CatchBusinessErrorAsync(() => PrintAsync(seats, exchangedTicket));

        var report = await ReconcileAndCloseAsync(seats, shiftId);

        Assert.Equal(new ShiftTotals(725_000, 475_000, 250_000, 425_000, 0), report.Totals);
        Assert.Equal((1_450_000m, 300_000m), (report.Totals.TongThu, report.Totals.TienMatBanGiao));
        await AssertSoldSeatsMatchPrintedTicketsAsync(seats, validTickets);
        seats.Employee.SignInAsSeller();
        var lateTickets = await seats.HoldAndIssueAsync((6, FullFare));
        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => seats.PayAsync(lateTickets)));
    }

    private static async Task<IReadOnlyList<IssuedTicket>> SellContestedSeatsByQrAsync(SeatTestContext seats)
    {
        var holds = await Task.WhenAll(
            Task.Run(() => seats.HoldAsync(SeatId(1), SeatId(2))),
            Task.Run(() => seats.HoldAsync(SeatId(2), SeatId(1))));
        var winner = Assert.Single(holds, hold => hold.Succeeded);
        Assert.Empty(holds.Single(hold => !hold.Succeeded).HeldSeats);

        var tickets = await seats.IssueAsync(
            [.. winner.HeldSeats.Select(seat => CreateRequest(seat, seat.MaCho == SeatId(1) ? FullFare : StudentFare))]);
        var transfer = await seats.RequestTransferAsync(tickets);
        await seats.PayAsync(tickets, PhuongThucTT.ChuyenKhoanQR, transfer.MaThamChieuNH);

        return tickets;
    }

    private static Task<byte[]> PrintAsync(SeatTestContext seats, params string[] ticketIds) =>
        seats.UseAsync((BoardingPassService service) => service.CreatePdfAsync(ticketIds));

    private static async Task<ShiftReport> ReconcileAndCloseAsync(SeatTestContext seats, string shiftId)
    {
        var paymentIds = (await seats.ReadPaymentsAsync()).Select(payment => payment.MaGiaoDich).ToArray();
        seats.Employee.SignInAsAccountant();

        return await seats.UseAsync(async (ShiftService service) =>
        {
            await service.ReconcileAsync(shiftId, paymentIds);
            return await service.CloseAsync(shiftId);
        });
    }

    private static async Task AssertSoldSeatsMatchPrintedTicketsAsync(SeatTestContext seats, string[] validTickets)
    {
        await using var context = seats.CreateDbContext();
        var printedTickets = await context.VeTau.Where(ticket => ticket.TrangThaiVe == TrangThaiVe.DaIn).ToListAsync();
        var soldSeats = await context.ChoNgoi.Where(seat => seat.TrangThaiCho == TrangThaiCho.DaBan).Select(seat => seat.MaCho).ToListAsync();

        Assert.Equal(validTickets.Order(), printedTickets.Select(ticket => ticket.MaVe).Order());
        Assert.Equal(printedTickets.Select(ticket => ticket.MaCho).Order(), soldSeats.Order());
        Assert.All(printedTickets, ticket => Assert.Equal(ticket.GiaVeGoc - ticket.TienGiamGia, ticket.ThanhTien));
    }
}
