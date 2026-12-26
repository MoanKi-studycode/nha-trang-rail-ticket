using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.IntegrationTests.Support;

public sealed class SignedInEmployee(VaiTro? role) : ICurrentEmployeeAccessor
{
    public Task<AuthenticatedEmployee?> GetAsync() =>
        Task.FromResult(role is null ? null : new AuthenticatedEmployee("NV-MAU", "Nhân viên mẫu", role.Value));
}
