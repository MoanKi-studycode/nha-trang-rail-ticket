using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Web.Components.Sales;

public sealed class PassengerDraft
{
    public string FullName { get; set; } = string.Empty;

    public string DocumentType { get; set; } = QuyTacHanhKhach.GiayToCccd;

    public string DocumentNumber { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string PolicyId { get; set; } = string.Empty;

    public string? Error { get; set; }

    public PassengerInput ToInput() => new(FullName, DocumentType, DocumentNumber, PhoneNumber);
}
