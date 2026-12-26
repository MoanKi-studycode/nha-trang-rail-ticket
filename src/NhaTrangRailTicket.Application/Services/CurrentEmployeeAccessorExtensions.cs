using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

internal static class CurrentEmployeeAccessorExtensions
{
    public static async Task<AuthenticatedEmployee> RequireRoleAsync(this ICurrentEmployeeAccessor accessor, VaiTro role)
    {
        var employee = await accessor.GetAsync();

        return employee?.VaiTro == role
            ? employee
            : throw new UnauthorizedAccessException($"Thao tác này yêu cầu vai trò {role}.");
    }
}
