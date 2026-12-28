using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Infrastructure.Persistence.Seed;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Support;

namespace NhaTrangRailTicket.IntegrationTests.Security;

public class AuthServiceTests
{
    private const string UserName = nameof(VaiTro.NhanVienBanVe);
    private readonly AdjustableTimeProvider _clock = new();

    [SqlServerFact]
    public async Task Correct_password_returns_employee_and_clears_failed_attempts()
    {
        await using var database = await CreateDatabaseAsync(SampleEmployees.Create(VaiTro.NhanVienBanVe));

        var failed = await LoginAsync(database, UserName, SampleEmployees.WrongPassword);
        Assert.Equal(LoginStatus.InvalidCredentials, failed.Status);
        Assert.Equal(1, (await ReadEmployeeAsync(database)).SoLanSaiMatKhau);

        var succeeded = await LoginAsync(database, UserName, SampleEmployees.CorrectPassword);
        Assert.Equal(LoginStatus.Succeeded, succeeded.Status);
        Assert.Equal(VaiTro.NhanVienBanVe, succeeded.Employee!.VaiTro);
        Assert.Equal(0, (await ReadEmployeeAsync(database)).SoLanSaiMatKhau);
    }

    [SqlServerFact]
    public async Task Unknown_user_gets_same_answer_as_wrong_password()
    {
        await using var database = await CreateDatabaseAsync(SampleEmployees.Create(VaiTro.NhanVienBanVe));

        var unknownUser = await LoginAsync(database, "khong-ton-tai", SampleEmployees.CorrectPassword);
        var wrongPassword = await LoginAsync(database, UserName, SampleEmployees.WrongPassword);

        Assert.Equal(new LoginResult(LoginStatus.InvalidCredentials), unknownUser);
        Assert.Equal(unknownUser, wrongPassword);
    }

    [SqlServerFact]
    public async Task Fifth_failure_locks_account_for_fifteen_minutes()
    {
        await using var database = await CreateDatabaseAsync(SampleEmployees.Create(VaiTro.NhanVienBanVe));
        for (var attempt = 1; attempt < AuthService.MaxFailedAttempts; attempt++)
        {
            Assert.Equal(LoginStatus.InvalidCredentials, (await LoginAsync(database, UserName, SampleEmployees.WrongPassword)).Status);
        }

        var lockedUntil = _clock.UtcNow.AddMinutes(15);
        Assert.Equal(
            new LoginResult(LoginStatus.LockedOut, LockedUntilUtc: lockedUntil),
            await LoginAsync(database, UserName, SampleEmployees.WrongPassword));

        _clock.Advance(TimeSpan.FromMinutes(15) - TimeSpan.FromSeconds(1));
        Assert.Equal(LoginStatus.LockedOut, (await LoginAsync(database, UserName, SampleEmployees.CorrectPassword)).Status);
        Assert.Equal(lockedUntil, (await ReadEmployeeAsync(database)).BiKhoaDen);

        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(LoginStatus.InvalidCredentials, (await LoginAsync(database, UserName, SampleEmployees.WrongPassword)).Status);
        Assert.Equal(LoginStatus.Succeeded, (await LoginAsync(database, UserName, SampleEmployees.CorrectPassword)).Status);
        Assert.Null((await ReadEmployeeAsync(database)).BiKhoaDen);
    }

    [SqlServerFact]
    public async Task Parallel_failures_are_all_counted()
    {
        await using var database = await CreateDatabaseAsync(SampleEmployees.Create(VaiTro.NhanVienBanVe));

        var results = await Task.WhenAll(Enumerable.Range(0, 10)
            .Select(_ => LoginAsync(database, UserName, SampleEmployees.WrongPassword)));

        Assert.Equal(AuthService.MaxFailedAttempts - 1, results.Count(result => result.Status == LoginStatus.InvalidCredentials));
        Assert.Equal(AuthService.MaxFailedAttempts, (await ReadEmployeeAsync(database)).SoLanSaiMatKhau);
    }

    [SqlServerFact]
    public async Task Employee_who_stopped_working_cannot_login()
    {
        await using var database = await CreateDatabaseAsync(SampleEmployees.Create(VaiTro.NhanVienBanVe, "Đã nghỉ việc"));

        Assert.Equal(new LoginResult(LoginStatus.NotWorking), await LoginAsync(database, UserName, SampleEmployees.CorrectPassword));
    }

    [SqlServerFact]
    public async Task Seeded_demo_accounts_can_login()
    {
        await using var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using var context = database.CreateContext();
        await DemoDataSeeder.SeedAsync(context, TimeProvider.System);
        var employees = await context.NhanVien.AsNoTracking().ToListAsync();

        Assert.Equal(Enum.GetValues<VaiTro>(), employees.Select(employee => employee.VaiTro).Order());
        foreach (var employee in employees)
        {
            var result = await LoginAsync(database, employee.TenDangNhap, DemoDataSeeder.DemoPassword);
            Assert.Equal(
                new LoginResult(LoginStatus.Succeeded, new AuthenticatedEmployee(employee.MaNhanVien, employee.HoTenNV, employee.VaiTro)),
                result);
        }
    }

    private static async Task<TemporaryDatabase> CreateDatabaseAsync(NhanVien employee)
    {
        var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using var context = database.CreateContext();
        context.Add(employee);
        await context.SaveChangesAsync();
        return database;
    }

    private async Task<LoginResult> LoginAsync(TemporaryDatabase database, string userName, string password)
    {
        await using var services = new ServiceCollection().AddRailTicketServices(database, _clock).BuildServiceProvider();
        await using var scope = services.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<AuthService>().LoginAsync(userName, password);
    }

    private static async Task<NhanVien> ReadEmployeeAsync(TemporaryDatabase database)
    {
        await using var context = database.CreateContext();
        return await context.NhanVien.AsNoTracking().SingleAsync();
    }
}
