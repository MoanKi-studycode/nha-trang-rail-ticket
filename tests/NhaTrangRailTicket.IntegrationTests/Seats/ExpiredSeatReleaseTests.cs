using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Seats;

public class ExpiredSeatReleaseTests
{
    [SqlServerFact]
    public async Task Only_expired_holds_are_released()
    {
        await using var seats = await CreateAsync();
        await seats.HoldAsync(SeatId(1), SeatId(2));
        await seats.AddTicketAsync(SeatId(1), TrangThaiVe.GiuTam);
        await seats.SellSeatAsync(SeatId(2));
        await seats.AddTicketAsync(SeatId(2), TrangThaiVe.DaIn);
        seats.Clock.Advance(TimeSpan.FromMinutes(1));
        await seats.HoldAsync(SeatId(3));
        seats.Clock.Advance(SeatReservationService.HoldDuration - TimeSpan.FromMinutes(1));

        var received = new List<SeatState>();
        using var screen = seats.Notifier.Subscribe(CarriageId, received.Add);

        Assert.Equal(1, await seats.ReleaseExpiredAsync());
        Assert.Equal([new SeatState(CarriageId, SeatId(1), TrangThaiCho.Trong, null)], received);
        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatId(1))).TrangThaiCho);
        Assert.Equal(TrangThaiVe.DaHuy, await seats.ReadTicketStatusAsync(SeatId(1)));
        Assert.Equal(TrangThaiCho.DaBan, (await seats.ReadSeatAsync(SeatId(2))).TrangThaiCho);
        Assert.Equal(TrangThaiVe.DaIn, await seats.ReadTicketStatusAsync(SeatId(2)));
        Assert.Equal(TrangThaiCho.GiuTam, (await seats.ReadSeatAsync(SeatId(3))).TrangThaiCho);
    }

    [SqlServerFact]
    public async Task Release_running_at_the_same_time_never_takes_seat_from_new_holder()
    {
        await using var seats = await CreateAsync();
        var seatIds = Enumerable.Range(1, 10).Select(SeatId).ToArray();
        await seats.HoldAsync(seatIds);
        seats.Clock.Advance(SeatReservationService.HoldDuration);

        var release = Task.Run(seats.ReleaseExpiredAsync);
        var holds = await Task.WhenAll(seatIds.Reverse().Select(seatId => Task.Run(() => seats.HoldAsync(seatId))));
        await release;

        Assert.All(holds, hold => Assert.True(hold.Succeeded));
        foreach (var heldSeat in holds.SelectMany(hold => hold.HeldSeats))
        {
            Assert.Equal(heldSeat.RowVersion, (await seats.ReadSeatAsync(heldSeat.MaCho)).RowVersion);
        }
    }

    [SqlServerFact]
    public async Task Background_service_releases_expired_seats()
    {
        await using var seats = await CreateAsync();
        await seats.HoldAsync(SeatId(1));
        seats.Clock.Advance(SeatReservationService.HoldDuration);

        var released = new TaskCompletionSource<SeatState>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var screen = seats.Notifier.Subscribe(CarriageId, state => released.TrySetResult(state));
        var backgroundService = Assert.Single(seats.Services.GetServices<IHostedService>());
        await backgroundService.StartAsync(CancellationToken.None);

        Assert.Equal(TrangThaiCho.Trong, (await released.Task.WaitAsync(TimeSpan.FromSeconds(10))).TrangThaiCho);
        await backgroundService.StopAsync(CancellationToken.None);
    }
}
