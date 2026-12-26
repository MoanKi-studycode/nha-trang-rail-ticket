using Microsoft.AspNetCore.Identity;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Infrastructure.Security;

internal sealed class PasswordVerifier : IPasswordVerifier
{
    private readonly PasswordHasher<NhanVien> _hasher = new();
    private readonly string _unknownEmployeeHash;

    public PasswordVerifier() =>
        _unknownEmployeeHash = _hasher.HashPassword(null!, Guid.NewGuid().ToString());

    public bool Verify(NhanVien? employee, string password)
    {
        var result = _hasher.VerifyHashedPassword(employee!, employee?.MatKhauHash ?? _unknownEmployeeHash, password);

        return employee is not null && result != PasswordVerificationResult.Failed;
    }
}
