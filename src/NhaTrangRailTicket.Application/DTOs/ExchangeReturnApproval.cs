namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ExchangeReturnApproval(string MaBienBan, decimal SoTienHoanTra, PaymentReceipt? NewTicketPayment);
