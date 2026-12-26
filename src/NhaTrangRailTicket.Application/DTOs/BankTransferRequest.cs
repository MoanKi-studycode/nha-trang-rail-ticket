namespace NhaTrangRailTicket.Application.DTOs;

public sealed record BankTransferRequest(string MaThamChieuNH, decimal SoTien, string QrContent);
