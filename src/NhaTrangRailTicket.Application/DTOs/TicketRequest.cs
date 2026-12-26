namespace NhaTrangRailTicket.Application.DTOs;

public sealed record TicketRequest(string MaCho, byte[] RowVersion, PassengerInput HanhKhach, string MaChinhSach);
