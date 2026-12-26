using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Application.Abstractions;

public interface ICurrentEmployeeAccessor
{
    Task<AuthenticatedEmployee?> GetAsync();
}
