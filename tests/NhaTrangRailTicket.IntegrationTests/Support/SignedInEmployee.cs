using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.IntegrationTests.Support;

public sealed class SignedInEmployee(VaiTro? role) : ICurrentEmployeeAccessor
{
    public const string DemoSellerId = "NV-BANVE";

    public string EmployeeId { get; set; } = DemoSellerId;

    public Task<AuthenticatedEmployee?> GetAsync() =>
        Task.FromResult(role is null ? null : new AuthenticatedEmployee(EmployeeId, "Nhân viên mẫu", role.Value));
}
