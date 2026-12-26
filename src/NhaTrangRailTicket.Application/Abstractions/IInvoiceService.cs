namespace NhaTrangRailTicket.Application.Abstractions;

public interface IInvoiceService
{
    Task<string> IssueLookupCodeAsync(string ticketId, decimal amount, CancellationToken cancellationToken = default);
}
