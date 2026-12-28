using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ShiftPayment(
    string MaGiaoDich,
    PhuongThucTT PhuongThucTT,
    decimal SoTienThanhToan,
    string? MaThamChieuNH,
    DateTime ThoiGianGiaoDich,
    TrangThaiDoiSoat TrangThaiDoiSoat);
