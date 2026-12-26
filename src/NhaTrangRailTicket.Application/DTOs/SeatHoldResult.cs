namespace NhaTrangRailTicket.Application.DTOs;

public sealed record SeatHoldResult(IReadOnlyList<HeldSeat> HeldSeats, IReadOnlyList<string> UnavailableSeatIds)
{
    public bool Succeeded => UnavailableSeatIds.Count == 0;
}
