namespace NhaTrangRailTicket.Application.DTOs;

public sealed record SeatTier(string ViTriTang, IReadOnlyList<SeatDetail> Seats);
