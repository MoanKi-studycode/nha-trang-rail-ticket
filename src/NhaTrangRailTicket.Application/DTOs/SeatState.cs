using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record SeatState(string MaToa, string MaCho, TrangThaiCho TrangThaiCho, DateTime? GiuTamHetHan);
