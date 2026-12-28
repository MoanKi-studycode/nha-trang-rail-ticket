using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Trips;

public class TrainScheduleServiceTests
{
    [SqlServerFact]
    public async Task Search_carriages_and_seat_map_reflect_current_seat_states()
    {
        await using var seats = await CreateAsync();
        await seats.HoldAsync(SeatId(1), SeatId(2));
        await seats.SellSeatAsync(SeatId(2));
        await using var scope = seats.Services.CreateAsyncScope();
        var schedule = scope.ServiceProvider.GetRequiredService<TrainScheduleService>();

        var trips = await schedule.SearchTripsAsync(new TripSearch("nha trang", "Hà Nội", null, "se"));
        Assert.Equal(["SE4", "SE2", "SE6"], trips.Select(trip => trip.MaChuyenTau));
        Assert.Equal(["SE2"], (await schedule.SearchTripsAsync(new TripSearch(NgayKhoiHanh: trips[1].NgayKhoiHanh, MacTau: "SE2"))).Select(trip => trip.MaChuyenTau));

        Assert.Equal([(1, 54), (2, 56), (3, 42), (4, 42), (5, 0), (6, 28), (7, 28), (8, 0)], await ReadAvailabilityAsync(schedule));
        var tier = Assert.Single(await schedule.GetSeatMapAsync(CarriageId));
        Assert.Equal(56, tier.Seats.Count);
        Assert.Equal([TrangThaiCho.GiuTam, TrangThaiCho.DaBan, TrangThaiCho.Trong], tier.Seats.Take(3).Select(seat => seat.TrangThaiCho));
        Assert.Equal(["T1", "T2", "T3"], (await schedule.GetSeatMapAsync("SE2-03")).Select(level => level.ViTriTang));

        seats.Clock.Advance(SeatReservationService.HoldDuration);
        Assert.Equal((1, 55), (await ReadAvailabilityAsync(schedule))[0]);
        Assert.Equal(TrangThaiCho.Trong, (await schedule.GetSeatMapAsync(CarriageId))[0].Seats[0].TrangThaiCho);
    }

    [SqlServerFact]
    public async Task Departed_trips_are_marked_and_hidden_on_request()
    {
        await using var seats = await CreateAsync();
        await seats.ScheduleDepartureAsync(new DateTime(2026, 1, 1, 15, 0, 0), "SE2");
        await seats.ScheduleDepartureAsync(new DateTime(2026, 1, 1, 15, 1, 0), "SE4");
        await seats.ScheduleDepartureAsync(new DateTime(2025, 12, 31, 23, 0, 0), "SNT2");
        await using var scope = seats.Services.CreateAsyncScope();
        var schedule = scope.ServiceProvider.GetRequiredService<TrainScheduleService>();

        var allTrips = await schedule.SearchTripsAsync(new TripSearch());
        var remainingTrips = await schedule.SearchTripsAsync(new TripSearch(AnChuyenDaChay: true));

        Assert.Equal([("SNT2", true), ("SE2", true), ("SE4", false), ("SE1", false)], allTrips.Take(4).Select(trip => (trip.MaChuyenTau, trip.DaKhoiHanh)));
        Assert.Equal(["SE4", "SE1", "SE6", "SE3", "SNT4", "SNT1"], remainingTrips.Select(trip => trip.MaChuyenTau));
        var stations = await schedule.GetStationsAsync();
        Assert.Equal(["Nha Trang", "Sài Gòn"], stations.GaDi);
        Assert.Equal(["Hà Nội", "Nha Trang", "Sài Gòn"], stations.GaDen);
    }

    [SqlServerFact]
    public async Task Supervisor_can_read_schedule_but_accountant_and_anonymous_cannot()
    {
        foreach (var (role, allowed) in new (VaiTro?, bool)[] { (VaiTro.TrucBan, true), (VaiTro.KeToan, false), (null, false) })
        {
            await using var seats = await CreateAsync(role);
            await using var scope = seats.Services.CreateAsyncScope();
            var schedule = scope.ServiceProvider.GetRequiredService<TrainScheduleService>();

            if (allowed)
            {
                Assert.Equal(8, (await schedule.SearchTripsAsync(new TripSearch())).Count);
                continue;
            }

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => schedule.SearchTripsAsync(new TripSearch()));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => schedule.GetStationsAsync());
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => schedule.GetCarriagesAsync("SE2"));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => schedule.GetSeatMapAsync(CarriageId));
        }
    }

    private static async Task<(int Number, int Available)[]> ReadAvailabilityAsync(TrainScheduleService schedule) =>
        [.. (await schedule.GetCarriagesAsync("SE2")).Select(carriage => (carriage.SoToa, carriage.SoChoTrong))];
}
