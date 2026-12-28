using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ShiftReport(
    string MaCaTruc,
    string TenCa,
    DateOnly NgayTruc,
    string TenNhanVienBanVe,
    string? TenNhanVienKeToan,
    DateTime GioBatDau,
    DateTime? GioKetThuc,
    TrangThaiChotCa TrangThaiChotCa,
    ShiftTotals Totals,
    IReadOnlyList<ShiftPayment> Payments);
