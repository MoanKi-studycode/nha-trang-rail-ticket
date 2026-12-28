using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ExchangePaymentConfirmation(string MaVeMoi, PhuongThucTT PhuongThucTT, string? MaThamChieuNH);
