using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Web.Security;

public static class EmployeePrincipal
{
    public static ClaimsPrincipal Create(AuthenticatedEmployee employee) =>
        new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, employee.MaNhanVien),
                new Claim(ClaimTypes.Name, employee.HoTenNV),
                new Claim(ClaimTypes.Role, employee.VaiTro.ToString())
            ],
            CookieAuthenticationDefaults.AuthenticationScheme));

    public static AuthenticatedEmployee? Read(ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.NameIdentifier) is { } employeeId
        && principal.FindFirstValue(ClaimTypes.Name) is { } fullName
        && Enum.TryParse<VaiTro>(principal.FindFirstValue(ClaimTypes.Role), out var role)
            ? new AuthenticatedEmployee(employeeId, fullName, role)
            : null;
}
