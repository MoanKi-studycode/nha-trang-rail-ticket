using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Sales;

public class TicketIssuingServiceTests
{
    [SqlServerFact]
    public async Task Group_tickets_share_booking_and_keep_price_snapshot_without_extending_hold()
    {
        await using var seats = await CreateAsync();
        var hold = await seats.HoldAsync(SeatId(1), SeatId(2));
        seats.Clock.Advance(TimeSpan.FromMinutes(5));

        var issued = await seats.IssueAsync(CreateRequest(hold.HeldSeats[0], StudentFare), CreateRequest(hold.HeldSeats[1], ChildFare));

        Assert.Equal(
            [new TicketPrice(250_000, 25_000, 225_000), new TicketPrice(250_000, 62_500, 187_500)],
            issued.Select(ticket => ticket.Price));
        Assert.Single(issued.Select(ticket => ticket.MaDatCho).Distinct());

        await using var context = seats.CreateDbContext();
        var tickets = await context.VeTau.Include(ticket => ticket.HanhKhach).Include(ticket => ticket.ChoNgoi).ToListAsync();
        Assert.Equal(2, tickets.Count);
        foreach (var ticket in tickets)
        {
            Assert.Equal(TrangThaiVe.GiuTam, ticket.TrangThaiVe);
            Assert.Equal("SE2", ticket.MaChuyenTau);
            Assert.Equal("NV-BANVE", ticket.MaNhanVien);
            Assert.Contains(ticket.MaVe, ticket.ChuoiQRCode);
            Assert.Equal("Khách Mẫu", ticket.HanhKhach.HoTen);
            Assert.Null(ticket.MaGiaoDich);
            Assert.Equal(TrangThaiCho.GiuTam, ticket.ChoNgoi.TrangThaiCho);
            Assert.Equal(hold.HeldSeats[0].GiuTamHetHan, ticket.ChoNgoi.GiuTamHetHan);
        }
    }

    [SqlServerFact]
    public async Task Lost_hold_is_rejected_and_nothing_is_saved()
    {
        await using var seats = await CreateAsync();
        var firstHold = (await seats.HoldAsync(SeatId(1))).HeldSeats.Single();
        var validSeat = (await seats.HoldAsync(SeatId(2))).HeldSeats.Single();

        Assert.Equal(BusinessError.SeatHoldLost, await CatchBusinessErrorAsync(() =>
            seats.IssueAsync(CreateRequest(validSeat), CreateRequest(firstHold with { RowVersion = new byte[8] }))));
        Assert.Equal(BusinessError.SeatHoldLost, await CatchBusinessErrorAsync(() =>
            seats.IssueAsync(CreateRequest(firstHold with { MaCho = "khong-ton-tai" }))));

        seats.Clock.Advance(SeatReservationService.HoldDuration);
        Assert.Equal(BusinessError.SeatHoldLost, await CatchBusinessErrorAsync(() => seats.IssueAsync(CreateRequest(firstHold))));

        Assert.True((await seats.HoldAsync(SeatId(1))).Succeeded);
        Assert.Equal(BusinessError.SeatHoldLost, await CatchBusinessErrorAsync(() => seats.IssueAsync(CreateRequest(firstHold))));
        await AssertRowCountsAsync(seats, 0);
    }

    [SqlServerFact]
    public async Task Same_seat_submitted_twice_at_once_creates_one_ticket()
    {
        await using var seats = await CreateAsync();
        var seat = (await seats.HoldAsync(SeatId(1))).HeldSeats.Single();

        var attempts = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Task.Run(async () =>
        {
            try
            {
                await seats.IssueAsync(CreateRequest(seat));
                return (BusinessError?)null;
            }
            catch (BusinessRuleException exception)
            {
                return exception.Error;
            }
        })));

        Assert.Single(attempts, error => error is null);
        Assert.Equal(4, attempts.Count(error => error == BusinessError.SeatAlreadyTicketed));
        await AssertRowCountsAsync(seats, 1);
    }

    [SqlServerFact]
    public async Task Invalid_policy_passenger_or_role_is_rejected()
    {
        await using var seats = await CreateAsync();
        var seat = (await seats.HoldAsync(SeatId(1))).HeldSeats.Single();

        Assert.Equal(BusinessError.DiscountPolicyNotActive, await CatchBusinessErrorAsync(() =>
            seats.IssueAsync(CreateRequest(seat, "khong-ton-tai"))));
        await Assert.ThrowsAsync<ValidationException>(() =>
            seats.IssueAsync(CreateRequest(seat) with { HanhKhach = new PassengerInput("", "CCCD", "1") }));
        await Assert.ThrowsAsync<ArgumentException>(() => seats.IssueAsync(CreateRequest(seat), CreateRequest(seat)));
        await AssertRowCountsAsync(seats, 0);

        await using var accountant = await CreateAsync(VaiTro.KeToan);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => accountant.IssueAsync(CreateRequest(seat)));
    }

    private static async Task AssertRowCountsAsync(SeatTestContext seats, int expected)
    {
        await using var context = seats.CreateDbContext();
        Assert.Equal(expected, await context.VeTau.CountAsync());
        Assert.Equal(expected, await context.HanhKhach.CountAsync());
    }
}
