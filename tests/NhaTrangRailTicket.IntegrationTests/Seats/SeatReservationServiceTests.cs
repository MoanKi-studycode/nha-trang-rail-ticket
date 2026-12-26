using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Seats;

public class SeatReservationServiceTests
{
    [SqlServerFact]
    public async Task Hold_lasts_ten_minutes_and_returns_current_row_version()
    {
        await using var seats = await CreateAsync();

        var result = await seats.HoldAsync(SeatId(1), SeatId(2), SeatId(1));

        Assert.True(result.Succeeded);
        Assert.Equal([SeatId(1), SeatId(2)], result.HeldSeats.Select(seat => seat.MaCho).Order());
        foreach (var heldSeat in result.HeldSeats)
        {
            var stored = await seats.ReadSeatAsync(heldSeat.MaCho);
            Assert.Equal(TrangThaiCho.GiuTam, stored.TrangThaiCho);
            Assert.Equal(seats.Clock.UtcNow.AddMinutes(10), stored.GiuTamHetHan);
            Assert.Equal(stored.GiuTamHetHan, heldSeat.GiuTamHetHan);
            Assert.Equal(stored.RowVersion, heldSeat.RowVersion);
        }
    }

    [SqlServerFact]
    public async Task Two_simultaneous_requests_for_one_seat_have_exactly_one_winner()
    {
        await using var seats = await CreateAsync();

        for (var number = 1; number <= 40; number++)
        {
            var seatId = SeatId(number);
            var results = await RunTogetherAsync(() => seats.HoldAsync(seatId), () => seats.HoldAsync(seatId));

            var winner = Assert.Single(results, result => result.Succeeded);
            var loser = Assert.Single(results, result => !result.Succeeded);
            Assert.Equal([seatId], loser.UnavailableSeatIds);
            Assert.Equal((await seats.ReadSeatAsync(seatId)).RowVersion, winner.HeldSeats.Single().RowVersion);
        }
    }

    [SqlServerFact]
    public async Task Overlapping_groups_never_hold_part_of_their_seats()
    {
        await using var seats = await CreateAsync();

        for (var first = 1; first <= 41; first += 5)
        {
            var firstGroup = Enumerable.Range(first, 3).Select(SeatId).ToArray();
            var secondGroup = Enumerable.Range(first + 2, 3).Reverse().Select(SeatId).ToArray();
            var heldBefore = await seats.CountHeldSeatsAsync();

            var results = await RunTogetherAsync(() => seats.HoldAsync(firstGroup), () => seats.HoldAsync(secondGroup));

            Assert.Single(results, result => result.Succeeded);
            Assert.Equal([SeatId(first + 2)], results.Single(result => !result.Succeeded).UnavailableSeatIds);
            Assert.Equal(heldBefore + 3, await seats.CountHeldSeatsAsync());
        }
    }

    [SqlServerFact]
    public async Task Held_sold_and_unknown_seats_are_reported_without_touching_the_rest()
    {
        await using var seats = await CreateAsync();
        await seats.HoldAsync(SeatId(1));
        await seats.SellSeatAsync(SeatId(2));

        var result = await seats.HoldAsync(SeatId(1), SeatId(2), SeatId(3), "khong-ton-tai");

        Assert.Empty(result.HeldSeats);
        Assert.Equal([SeatId(1), SeatId(2), "khong-ton-tai"], result.UnavailableSeatIds);
        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatId(3))).TrangThaiCho);
    }

    [SqlServerFact]
    public async Task Seat_can_be_held_again_only_after_expiry_and_old_ticket_is_cancelled()
    {
        await using var seats = await CreateAsync();
        var firstHold = await seats.HoldAsync(SeatId(1));
        await seats.AddTicketAsync(SeatId(1), TrangThaiVe.GiuTam);

        seats.Clock.Advance(SeatReservationService.HoldDuration - TimeSpan.FromSeconds(1));
        Assert.False((await seats.HoldAsync(SeatId(1))).Succeeded);
        Assert.Equal(TrangThaiVe.GiuTam, await seats.ReadTicketStatusAsync(SeatId(1)));

        seats.Clock.Advance(TimeSpan.FromSeconds(1));
        var secondHold = await seats.HoldAsync(SeatId(1));
        Assert.True(secondHold.Succeeded);
        Assert.NotEqual(firstHold.HeldSeats.Single().RowVersion, secondHold.HeldSeats.Single().RowVersion);
        Assert.Equal(TrangThaiVe.DaHuy, await seats.ReadTicketStatusAsync(SeatId(1)));
    }

    [SqlServerFact]
    public async Task Only_successful_hold_notifies_screens_of_the_same_carriage()
    {
        await using var seats = await CreateAsync();
        var received = new List<SeatState>();
        var receivedByOtherCarriage = new List<SeatState>();
        using var brokenScreen = seats.Notifier.Subscribe(CarriageId, _ => throw new InvalidOperationException());
        using var otherCarriage = seats.Notifier.Subscribe("SE2-02", receivedByOtherCarriage.Add);
        var screen = seats.Notifier.Subscribe(CarriageId, received.Add);

        Assert.True((await seats.HoldAsync(SeatId(1))).Succeeded);
        Assert.False((await seats.HoldAsync(SeatId(1), SeatId(2))).Succeeded);
        screen.Dispose();
        Assert.True((await seats.HoldAsync(SeatId(3))).Succeeded);

        Assert.Equal([new SeatState(CarriageId, SeatId(1), TrangThaiCho.GiuTam, seats.Clock.UtcNow.AddMinutes(10))], received);
        Assert.Empty(receivedByOtherCarriage);
    }

    [SqlServerFact]
    public async Task Only_seller_can_hold_seats()
    {
        foreach (var role in new VaiTro?[] { VaiTro.KeToan, VaiTro.TrucBan, null })
        {
            await using var seats = await CreateAsync(role);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => seats.HoldAsync(SeatId(1)));
            Assert.Equal(0, await seats.CountHeldSeatsAsync());
        }
    }

    private static Task<SeatHoldResult[]> RunTogetherAsync(params Func<Task<SeatHoldResult>>[] counters)
    {
        var startLine = new Barrier(counters.Length);
        return Task.WhenAll(counters.Select(counter => Task.Factory.StartNew(
            () =>
            {
                startLine.SignalAndWait();
                return counter();
            },
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default).Unwrap()));
    }
}
