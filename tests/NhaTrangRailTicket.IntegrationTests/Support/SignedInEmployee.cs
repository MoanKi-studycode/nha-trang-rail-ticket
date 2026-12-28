using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.IntegrationTests.Support;

public sealed class SignedInEmployee(VaiTro? role) : ICurrentEmployeeAccessor
{
    public const string DemoSellerId = "NV-BANVE";
    public const string DemoSupervisorId = "NV-TRUCBAN";

    public string EmployeeId { get; set; } = DemoSellerId;

    public const string DemoAccountantId = "NV-KETOAN";

    public VaiTro? Role { get; set; } = role;

    public Task<AuthenticatedEmployee?> GetAsync() =>
        Task.FromResult(Role is null ? null : new AuthenticatedEmployee(EmployeeId, "Nhân viên mẫu", Role.Value));

    public void SignInAsSeller() => (EmployeeId, Role) = (DemoSellerId, VaiTro.NhanVienBanVe);

    public void SignInAsAccountant() => (EmployeeId, Role) = (DemoAccountantId, VaiTro.KeToan);

    public void SignInAsSupervisor() => (EmployeeId, Role) = (DemoSupervisorId, VaiTro.TrucBan);
}
