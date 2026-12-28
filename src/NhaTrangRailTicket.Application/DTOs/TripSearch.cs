namespace NhaTrangRailTicket.Application.DTOs;

public sealed record TripSearch(
    string? GaDi = null,
    string? GaDen = null,
    DateOnly? NgayKhoiHanh = null,
    string? MacTau = null,
    bool AnChuyenDaChay = false);
