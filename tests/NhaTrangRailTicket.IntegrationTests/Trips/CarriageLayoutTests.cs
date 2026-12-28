using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Web.Components.Trips;

namespace NhaTrangRailTicket.IntegrationTests.Trips;

public class CarriageLayoutTests
{
    [Fact]
    public void Seats_snake_through_the_carriage_column_by_column()
    {
        Assert.Equal([1, 8, 9, 16], SeatsInRow(1));
        Assert.Equal([2, 7, 10, 15], SeatsInRow(2));
        Assert.Equal([4, 5, 12, 13], SeatsInRow(4));
        Assert.Equal([1, 1, 2, 14], new[] { 1, 4, 5, 56 }.Select(CarriageLayout.ColumnOf));
        Assert.Equal(14, CarriageLayout.CountColumns(56));
    }

    [Theory]
    [InlineData(3, 42, 2, new[] { 11, 12, 9, 10, 7, 8 })]
    [InlineData(2, 28, 2, new[] { 7, 8, 5, 6 })]
    public void Berths_are_grouped_by_compartment_from_top_tier_down(int tierCount, int berthCount, int compartmentNumber, int[] expected)
    {
        var tiers = Enumerable.Range(1, berthCount)
            .GroupBy(number => (number - 1) / 2 % tierCount + 1)
            .Select(tier => new SeatTier($"T{tier.Key}", [.. tier.Select(CreateSeat)]))
            .ToList();

        var compartments = CarriageLayout.SplitIntoCompartments(tiers);

        Assert.Equal(7, compartments.Count);
        var compartment = compartments[compartmentNumber - 1];
        Assert.Equal(compartmentNumber, compartment.Number);
        Assert.Equal(expected, compartment.TiersFromTop.SelectMany(tier => tier.Seats).Select(seat => seat.SoCho));
    }

    private static int[] SeatsInRow(int row) => [.. Enumerable.Range(1, 16).Where(seat => CarriageLayout.RowOf(seat) == row)];

    private static SeatDetail CreateSeat(int number) => new($"C{number}", number, 100_000m, TrangThaiCho.Trong, null);
}
