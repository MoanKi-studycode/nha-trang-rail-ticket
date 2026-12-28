namespace NhaTrangRailTicket.Application.DTOs;

public sealed record AuditLogPage(IReadOnlyList<AuditLogEntry> Entries, int Trang, bool CoTrangSau);
