using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using NhaTrangRailTicket.Application.DTOs;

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
}
