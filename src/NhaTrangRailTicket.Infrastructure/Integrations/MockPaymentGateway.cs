using System.Collections.Concurrent;
using System.Globalization;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Infrastructure.Integrations;

internal sealed class MockPaymentGateway(TimeProvider timeProvider) : IPaymentGateway
{
    private static readonly TimeSpan VietnamUtcOffset = TimeSpan.FromHours(7);
    private readonly ConcurrentDictionary<string, decimal> _amountByReference = new();

    public Task<BankTransferRequest> CreateTransferRequestAsync(decimal amount, CancellationToken cancellationToken = default)
    {
        string reference;
        do
        {
            reference = CreateReference();
        }
        while (!_amountByReference.TryAdd(reference, amount));

        var qrContent = string.Create(CultureInfo.InvariantCulture, $"VIETQR-MOCK|{reference}|{amount:0}|VND");
        return Task.FromResult(new BankTransferRequest(reference, amount, qrContent));
    }

    public Task<bool> IsTransferRequestValidAsync(string reference, decimal amount, CancellationToken cancellationToken = default) =>
        Task.FromResult(_amountByReference.TryGetValue(reference, out var requestedAmount) && requestedAmount == amount);

    private string CreateReference()
    {
        var vietnamNow = timeProvider.GetUtcNow().ToOffset(VietnamUtcOffset);
        return string.Create(CultureInfo.InvariantCulture, $"MOCK-{vietnamNow:yyyyMMdd}-{MockCode.Create()}");
    }
}
