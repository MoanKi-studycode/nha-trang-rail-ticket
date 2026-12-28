using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record SeatDetail(string MaCho, int SoCho, decimal DonGiaGoc, TrangThaiCho TrangThaiCho, DateTime? GiuTamHetHan);
