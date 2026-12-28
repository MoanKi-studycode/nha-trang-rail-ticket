using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ShiftSummary(
    string MaCaTruc,
    string TenCa,
    DateOnly NgayTruc,
    string TenNhanVienBanVe,
    DateTime GioBatDau,
    DateTime? GioKetThuc,
    TrangThaiChotCa TrangThaiChotCa);
