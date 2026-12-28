using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Infrastructure.Persistence;
using NhaTrangRailTicket.Infrastructure.Persistence.Seed;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Support;

namespace NhaTrangRailTicket.IntegrationTests.Seats;

public sealed class SeatTestContext : IAsyncDisposable
{
    public const string CarriageId = "SE2-01";
    private readonly TemporaryDatabase _database;

    private SeatTestContext(
        TemporaryDatabase database,
        AdjustableTimeProvider clock,
        VaiTro? signedInRole,
        Action<IServiceCollection>? configureServices)
    {
        _database = database;
        Clock = clock;
        Employee = new SignedInEmployee(signedInRole);
        Services = CreateServicesFor(Employee, configureServices);
    }

    public AdjustableTimeProvider Clock { get; }

    public SignedInEmployee Employee { get; }

    public ServiceProvider Services { get; }

    public TemporaryDatabase Database => _database;

    public SeatStateNotifier Notifier => Services.GetRequiredService<SeatStateNotifier>();

    public static async Task<SeatTestContext> CreateAsync(
        VaiTro? signedInRole = VaiTro.NhanVienBanVe,
        Action<IServiceCollection>? configureServices = null)
    {
        var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using var context = database.CreateContext();
        var clock = new AdjustableTimeProvider();
        await DemoDataSeeder.SeedAsync(context, clock);
        return new SeatTestContext(database, clock, signedInRole, configureServices);
    }

    public ServiceProvider CreateServicesFor(SignedInEmployee employee, Action<IServiceCollection>? configureServices = null)
    {
        var services = new ServiceCollection()
            .AddRailTicketServices(_database, Clock)
            .AddSingleton<ICurrentEmployeeAccessor>(employee);
        configureServices?.Invoke(services);

        return services.BuildServiceProvider();
    }

    public AppDbContext CreateDbContext() => _database.CreateContext();

    public static string SeatId(int number) => $"{CarriageId}-{number:D2}";

    public async Task<SeatHoldResult> HoldAsync(params string[] seatIds)
    {
        await using var scope = Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<SeatReservationService>().HoldAsync(seatIds);
    }

    public async Task<int> ReleaseExpiredAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ExpiredSeatReleaseService>().ReleaseAllAsync();
    }

    public async Task<ChoNgoi> ReadSeatAsync(string seatId)
    {
        await using var context = _database.CreateContext();
        return await context.ChoNgoi.AsNoTracking().SingleAsync(seat => seat.MaCho == seatId);
    }

    public async Task<TrangThaiVe> ReadTicketStatusAsync(string seatId)
    {
        await using var context = _database.CreateContext();
        return await context.VeTau.Where(ticket => ticket.MaCho == seatId).Select(ticket => ticket.TrangThaiVe).SingleAsync();
    }

    public async Task<int> CountHeldSeatsAsync()
    {
        await using var context = _database.CreateContext();
        return await context.ChoNgoi.CountAsync(seat => seat.TrangThaiCho == TrangThaiCho.GiuTam);
    }

    public async Task SellSeatAsync(string seatId)
    {
        await using var context = _database.CreateContext();
        var seat = await context.ChoNgoi.SingleAsync(candidate => candidate.MaCho == seatId);
        seat.TrangThaiCho = TrangThaiCho.DaBan;
        seat.GiuTamHetHan = null;
        await context.SaveChangesAsync();
    }

    public async Task AddTicketAsync(string seatId, TrangThaiVe status)
    {
        await using var context = _database.CreateContext();
        context.Add(new VeTau
        {
            MaVe = $"VE-{seatId}",
            MaChinhSach = "CS-TOANVE",
            MaCho = seatId,
            MaChuyenTau = "SE2",
            MaHanhKhach = $"HK-{seatId}",
            HanhKhach = new HanhKhach
            {
                MaHanhKhach = $"HK-{seatId}",
                HoTen = "Khách mẫu",
                LoaiGiayTo = "CCCD",
                SoGiayTo_NgaySinh = "GIAY-TO-MAU"
            },
            MaNhanVien = "NV-BANVE",
            MaDatCho = "DC-MAU",
            ChuoiQRCode = seatId,
            GiaVeGoc = 250_000,
            TienGiamGia = 0,
            ThanhTien = 250_000,
            NgayGioLap = Clock.UtcNow,
            TrangThaiVe = status
        });
        await context.SaveChangesAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await Services.DisposeAsync();
        await _database.DisposeAsync();
    }
}
