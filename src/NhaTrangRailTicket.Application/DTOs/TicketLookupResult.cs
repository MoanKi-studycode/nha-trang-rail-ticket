namespace NhaTrangRailTicket.Application.DTOs;

public sealed record TicketLookupResult(TicketDetails Ticket, bool CoBienBan, bool DaKhoiHanh);
