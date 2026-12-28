using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Exchanges;

public class ExchangeReturnQueryTests
{
    [SqlServerFact]
    public async Task Record_list_follows_an_exchange_from_request_to_approval()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        await seats.SellTicketAsync(9);
        var oldTicket = await seats.SellTicketAsync(1);
        var firstNewTicket = await seats.IssueHeldTicketAsync(2);
        var recordId = (await seats.SubmitAsync(oldTicket, rate: 10, firstNewTicket)).MaBienBan;

        var submitted = Assert.Single(await GetRecentAsync(seats));
        Assert.Equal((TrangThaiPheDuyet.ChoDuyet, true, null), (submitted.TrangThaiPheDuyet, submitted.VeMoiConHan, submitted.CachThuTienVeMoi));
        Assert.Equal((225_000m, 25_000m), (submitted.SoTienHoanTra, submitted.SoTienThuThem));
        Assert.Equal((oldTicket, firstNewTicket), (submitted.VeCu.MaVe, submitted.VeMoi?.MaVe));

        await seats.ConfirmPaymentAsync(recordId, PhuongThucTT.POS);
        Assert.Equal(PhuongThucTT.POS, (await GetRecentAsync(seats))[0].CachThuTienVeMoi);

        var secondNewTicket = await seats.IssueHeldTicketAsync(3);
        await seats.ReplaceNewTicketAsync(recordId, secondNewTicket);
        Assert.Null((await GetRecentAsync(seats))[0].CachThuTienVeMoi);

        seats.Clock.Advance(SeatReservationService.HoldDuration);
        Assert.False((await GetRecentAsync(seats))[0].VeMoiConHan);

        await seats.ReplaceNewTicketAsync(recordId, await seats.IssueHeldTicketAsync(4));
        await seats.ConfirmPaymentAsync(recordId);
        await seats.ApproveAsync(recordId);
        var approved = Assert.Single(await GetRecentAsync(seats));
        Assert.Equal(
            (TrangThaiPheDuyet.DaDoiVe, TrangThaiVe.DaHuy, TrangThaiVe.DaIn),
            (approved.TrangThaiPheDuyet, approved.VeCu.TrangThaiVe, approved.VeMoi!.TrangThaiVe));
    }

    [SqlServerFact]
    public async Task Pending_records_come_first_and_sellers_see_only_their_own()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var pendingId = (await seats.SubmitAsync(await seats.SellTicketAsync(1))).MaBienBan;
        seats.Clock.Advance(TimeSpan.FromMinutes(1));
        var approvedId = (await seats.SubmitAsync(await seats.SellTicketAsync(2))).MaBienBan;
        await seats.ApproveAsync(approvedId);

        Assert.Equal([pendingId, approvedId], (await GetRecentAsync(seats)).Select(record => record.MaBienBan));

        seats.Employee.SignInAsSeller();
        seats.Employee.EmployeeId = "NV-KHAC";
        Assert.Empty(await GetRecentAsync(seats));

        seats.Employee.SignInAsAccountant();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GetRecentAsync(seats));
    }

    [SqlServerFact]
    public async Task Ticket_is_found_by_any_printed_code_with_its_eligibility()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var booking = await seats.HoldAndIssueAsync((1, SalesScenario.FullFare), (2, SalesScenario.StudentFare));
        var receipt = await seats.PayAsync(booking);

        Assert.Equal([1, 2], (await FindAsync(seats, booking[0].MaDatCho)).Select(result => result.Ticket.SoCho));
        Assert.Equal(booking[1].MaVe, Assert.Single(await FindAsync(seats, $" {booking[1].MaVe.ToLowerInvariant()} ")).Ticket.MaVe);
        var paidTicket = receipt.Tickets[0];
        var found = Assert.Single(await FindAsync(seats, paidTicket.MaTraCuuHoaDon));
        Assert.Equal((paidTicket.MaVe, false, false), (found.Ticket.MaVe, found.CoBienBan, found.DaKhoiHanh));
        Assert.Empty(await FindAsync(seats, " "));
        Assert.Empty(await FindAsync(seats, "VE-KHONG-CO"));

        await seats.SubmitAsync(paidTicket.MaVe);
        await using (var context = seats.CreateDbContext())
        {
            await context.ChuyenTau.ExecuteUpdateAsync(update => update.SetProperty(trip => trip.NgayKhoiHanh, new DateOnly(2025, 12, 31)));
        }

        found = Assert.Single(await FindAsync(seats, paidTicket.MaVe));
        Assert.Equal((true, true), (found.CoBienBan, found.DaKhoiHanh));

        seats.Employee.SignInAsAccountant();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => FindAsync(seats, paidTicket.MaVe));
    }

    private static Task<IReadOnlyList<ExchangeReturnRecord>> GetRecentAsync(SeatTestContext seats) =>
        seats.UseAsync((ExchangeReturnQueryService service) => service.GetRecentAsync());

    private static Task<IReadOnlyList<TicketLookupResult>> FindAsync(SeatTestContext seats, string code) =>
        seats.UseAsync((TicketLookupService service) => service.FindAsync(code));
}
