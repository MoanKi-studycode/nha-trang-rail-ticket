using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record PaymentRequest(IReadOnlyCollection<string> TicketIds, PhuongThucTT PhuongThucTT, string? MaThamChieuNH = null);
