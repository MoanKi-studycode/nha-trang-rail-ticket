using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Application.Abstractions;

public interface IPaymentGateway
{
    Task<BankTransferRequest> CreateTransferRequestAsync(decimal amount, CancellationToken cancellationToken = default);

    Task<bool> IsTransferRequestValidAsync(string reference, decimal amount, CancellationToken cancellationToken = default);
}
