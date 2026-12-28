using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Infrastructure.Persistence.Seed;
using NhaTrangRailTicket.IntegrationTests.Support;

namespace NhaTrangRailTicket.IntegrationTests.Persistence;

public class DemoDataSeederTests
{
    private const int TrainCount = 8;
    private const int SeatsPerNorthSouthTrain = 252;
    private const int SeatsPerRegionalTrain = 126;
    private static readonly DateOnly FirstDeparture = new(2026, 1, 8);

    [SqlServerFact]
    public async Task Restarting_adds_new_trips_only_when_none_is_far_enough_ahead()
    {
        await using var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        var clock = new AdjustableTimeProvider();

        await SeedAsync(database, clock);
        await SeedAsync(database, clock);
        clock.Advance(TimeSpan.FromDays(5));
        await SeedAsync(database, clock);
        Assert.Equal([(FirstDeparture, TrainCount)], await CountTripsByDateAsync(database));

        clock.Advance(TimeSpan.FromDays(1));
        await SeedAsync(database, clock);
        await SeedAsync(database, clock);

        Assert.Equal(
            [(FirstDeparture, TrainCount), (new DateOnly(2026, 1, 14), TrainCount)],
            await CountTripsByDateAsync(database));
        await using var context = database.CreateContext();
        Assert.Equal(SeatsPerRegionalTrain, await context.ChoNgoi.CountAsync(seat => seat.ToaXe.MaChuyenTau == "SNT2-260114"));
        Assert.Equal(2 * (5 * SeatsPerNorthSouthTrain + 3 * SeatsPerRegionalTrain), await context.ChoNgoi.CountAsync());
        Assert.Equal(
            ["NML", "NML", "BnL", "BnL", "HC", "AnL", "AnL", "CV"],
            await context.ToaXe.Where(carriage => carriage.MaChuyenTau == "SE2").OrderBy(carriage => carriage.SoToa).Select(carriage => carriage.LoaiToa).ToListAsync());
        Assert.Equal(
            ["T1", "T1", "T2", "T2", "T3", "T3", "T1"],
            await context.ChoNgoi.Where(seat => seat.MaToa == "SE2-03" && seat.SoCho <= 7).OrderBy(seat => seat.SoCho).Select(seat => seat.ViTriTang).ToListAsync());
    }

    private static async Task SeedAsync(TemporaryDatabase database, TimeProvider clock)
    {
        await using var context = database.CreateContext();
        await DemoDataSeeder.SeedAsync(context, clock);
    }

    private static async Task<(DateOnly Date, int Count)[]> CountTripsByDateAsync(TemporaryDatabase database)
    {
        await using var context = database.CreateContext();
        var trips = await context.ChuyenTau.AsNoTracking().ToListAsync();
        return [.. trips.GroupBy(trip => trip.NgayKhoiHanh).OrderBy(group => group.Key).Select(group => (group.Key, group.Count()))];
    }
}
