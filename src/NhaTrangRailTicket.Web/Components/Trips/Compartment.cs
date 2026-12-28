using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Web.Components.Trips;

public sealed record Compartment(int Number, IReadOnlyList<SeatTier> TiersFromTop);
