namespace NhaTrangRailTicket.Application.DTOs;

public sealed record IssuedTicket(string MaVe, string MaDatCho, string MaCho, TicketPrice Price, DateTime GiuTamHetHan);
