using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Web.Components.Trips;

public static class CarriageLayout
{
    public const int SeatsPerColumn = 4;
    private const int BerthsPerTier = 2;

    public static int CountColumns(int seatCount) => (seatCount + SeatsPerColumn - 1) / SeatsPerColumn;

    public static int ColumnOf(int seatNumber) => (seatNumber - 1) / SeatsPerColumn + 1;

    public static int RowOf(int seatNumber)
    {
        var positionInColumn = (seatNumber - 1) % SeatsPerColumn + 1;
        var isNumberedDownwards = ColumnOf(seatNumber) % 2 == 1;

        return isNumberedDownwards ? positionInColumn : SeatsPerColumn + 1 - positionInColumn;
    }

    public static IReadOnlyList<Compartment> SplitIntoCompartments(IReadOnlyList<SeatTier> tiers)
    {
        var berthsPerCompartment = tiers.Count * BerthsPerTier;

        return [.. tiers
            .SelectMany(tier => tier.Seats, (tier, seat) => (tier.ViTriTang, Seat: seat))
            .GroupBy(berth => (berth.Seat.SoCho - 1) / berthsPerCompartment + 1)
            .OrderBy(compartment => compartment.Key)
            .Select(compartment => new Compartment(
                compartment.Key,
                [.. compartment
                    .GroupBy(berth => berth.ViTriTang, berth => berth.Seat)
                    .OrderByDescending(tier => tier.Key, StringComparer.Ordinal)
                    .Select(tier => new SeatTier(tier.Key, [.. tier.OrderBy(seat => seat.SoCho)]))]))];
    }
}
