using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Web.Security;

namespace NhaTrangRailTicket.IntegrationTests.Security;

public class AuthorizationPolicyTests
{
    private static readonly Dictionary<string, VaiTro> RoleByPolicy = new()
    {
        [AuthorizationPolicies.RequireSeller] = VaiTro.NhanVienBanVe,
        [AuthorizationPolicies.RequireAccountant] = VaiTro.KeToan,
        [AuthorizationPolicies.RequireSupervisor] = VaiTro.TrucBan
    };

    [Theory]
    [InlineData(AuthorizationPolicies.RequireSeller)]
    [InlineData(AuthorizationPolicies.RequireAccountant)]
    [InlineData(AuthorizationPolicies.RequireSupervisor)]
    public async Task Policy_accepts_only_its_own_role(string policy)
    {
        await using var services = new ServiceCollection().AddLogging().AddRailTicketSecurity().BuildServiceProvider();
        var authorization = services.GetRequiredService<IAuthorizationService>();

        foreach (var role in Enum.GetValues<VaiTro>())
        {
            var principal = EmployeePrincipal.Create(new AuthenticatedEmployee("NV01", "Nhân viên mẫu", role));
            Assert.Equal(RoleByPolicy[policy] == role, (await authorization.AuthorizeAsync(principal, policy)).Succeeded);
        }

        Assert.False((await authorization.AuthorizeAsync(new ClaimsPrincipal(new ClaimsIdentity()), policy)).Succeeded);
    }
}
