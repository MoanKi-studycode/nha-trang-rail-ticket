using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record PaymentReceipt(
    string MaGiaoDich,
    PhuongThucTT PhuongThucTT,
    decimal SoTienThanhToan,
    string? MaThamChieuNH,
    IReadOnlyList<PaidTicket> Tickets);
