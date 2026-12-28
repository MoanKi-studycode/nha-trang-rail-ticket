namespace NhaTrangRailTicket.Application.DTOs;

public sealed record AuditLogSearch(string? HanhDong = null, DateOnly? Ngay = null, string? KhoaBanGhi = null, int Trang = 1);
