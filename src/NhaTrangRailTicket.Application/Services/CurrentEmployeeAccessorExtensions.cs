using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

internal static class CurrentEmployeeAccessorExtensions
{
    public static async Task<AuthenticatedEmployee> RequireRoleAsync(this ICurrentEmployeeAccessor accessor, params VaiTro[] allowedRoles)
    {
        var employee = await accessor.GetAsync();

        return employee is not null && allowedRoles.Contains(employee.VaiTro)
            ? employee
            : throw new UnauthorizedAccessException($"Thao tác này yêu cầu vai trò {string.Join(" hoặc ", allowedRoles)}.");
    }
}
