namespace NhaTrangRailTicket.Application.Services;

public sealed class BusinessRuleException(BusinessError error, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public BusinessError Error { get; } = error;
}
