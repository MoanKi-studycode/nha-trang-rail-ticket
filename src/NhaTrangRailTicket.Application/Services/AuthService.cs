using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class AuthService(IAppDbContextFactory contextFactory, IPasswordVerifier passwordVerifier, TimeProvider timeProvider)
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    public async Task<LoginResult> LoginAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var employee = await FindAndLockRowAsync(context, userName, cancellationToken);
        var result = Evaluate(employee, password);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    private static Task<NhanVien?> FindAndLockRowAsync(IAppDbContext context, string userName, CancellationToken cancellationToken) =>
        context.NhanVien
            .FromSql($"SELECT * FROM NHANVIEN WITH (UPDLOCK, ROWLOCK) WHERE TenDangNhap = {userName}")
            .SingleOrDefaultAsync(cancellationToken);

    private LoginResult Evaluate(NhanVien? employee, string password)
    {
        var now = timeProvider.GetUtcNowInSeconds();
        if (employee is not null && QuyTacNhanVien.DangBiKhoa(employee, now))
        {
            return new LoginResult(LoginStatus.LockedOut, LockedUntilUtc: employee.BiKhoaDen);
        }

        var passwordMatches = passwordVerifier.Verify(employee, password);
        if (employee is null)
        {
            return new LoginResult(LoginStatus.InvalidCredentials);
        }

        ClearExpiredLockout(employee);

        return passwordMatches ? AcceptPassword(employee) : RegisterFailedAttempt(employee, now);
    }

    private static void ClearExpiredLockout(NhanVien employee)
    {
        if (employee.BiKhoaDen is not null)
        {
            employee.BiKhoaDen = null;
            employee.SoLanSaiMatKhau = 0;
        }
    }

    private static LoginResult AcceptPassword(NhanVien employee)
    {
        employee.SoLanSaiMatKhau = 0;

        return QuyTacNhanVien.DangLamViec(employee)
            ? new LoginResult(LoginStatus.Succeeded, new AuthenticatedEmployee(employee.MaNhanVien, employee.HoTenNV, employee.VaiTro))
            : new LoginResult(LoginStatus.NotWorking);
    }

    private static LoginResult RegisterFailedAttempt(NhanVien employee, DateTime now)
    {
        employee.SoLanSaiMatKhau++;
        if (employee.SoLanSaiMatKhau < MaxFailedAttempts)
        {
            return new LoginResult(LoginStatus.InvalidCredentials);
        }

        employee.BiKhoaDen = now.Add(LockoutDuration);
        return new LoginResult(LoginStatus.LockedOut, LockedUntilUtc: employee.BiKhoaDen);
    }
}
