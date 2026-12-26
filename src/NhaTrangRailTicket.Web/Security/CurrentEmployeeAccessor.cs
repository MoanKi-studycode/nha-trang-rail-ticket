using Microsoft.AspNetCore.Components.Authorization;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Web.Security;

internal sealed class CurrentEmployeeAccessor(AuthenticationStateProvider authenticationStateProvider) : ICurrentEmployeeAccessor
{
    public async Task<AuthenticatedEmployee?> GetAsync() =>
        EmployeePrincipal.Read((await authenticationStateProvider.GetAuthenticationStateAsync()).User);
}
