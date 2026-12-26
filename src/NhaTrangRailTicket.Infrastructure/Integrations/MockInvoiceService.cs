using NhaTrangRailTicket.Application.Abstractions;

namespace NhaTrangRailTicket.Infrastructure.Integrations;

internal sealed class MockInvoiceService : IInvoiceService
{
    public Task<string> IssueLookupCodeAsync(string ticketId, decimal amount, CancellationToken cancellationToken = default) =>
        Task.FromResult($"HD-MOCK-{MockCode.Create()}");
}
