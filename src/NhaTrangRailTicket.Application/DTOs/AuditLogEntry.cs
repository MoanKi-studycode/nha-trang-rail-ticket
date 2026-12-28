namespace NhaTrangRailTicket.Application.DTOs;

public sealed record AuditLogEntry(
    long Id,
    DateTime ThoiGian,
    string? HoTenNV,
    string HanhDong,
    string KhoaBanGhi,
    IReadOnlyList<AuditLogField> Fields);
