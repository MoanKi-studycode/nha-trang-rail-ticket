using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Seed;

public static class DemoDataSeeder
{
    public const string DemoPassword = "Demo@123456";
    private const int VietnamUtcOffsetHours = 7;
    private const int DaysUntilNewDeparture = 7;
    private const int MinimumDaysUntilNextDeparture = 2;

    private sealed record TripSeed(string TrainCode, string From, string To, TimeOnly DepartureTime);

    private sealed record CarriageSeed(int Number, string Type, int SeatCount, int TierCount, decimal BasePrice);

    private static readonly TripSeed[] Trips =
    [
        new("SE2", "Nha Trang", "Hà Nội", new TimeOnly(5, 30)),
        new("SE4", "Nha Trang", "Hà Nội", new TimeOnly(3, 15)),
        new("SNT2", "Sài Gòn", "Nha Trang", new TimeOnly(20, 30)),
        new("SNT4", "Sài Gòn", "Nha Trang", new TimeOnly(21, 45))
    ];

    private static readonly CarriageSeed[] Carriages =
    [
        new(1, "Ngồi mềm", 48, 1, 250_000m),
        new(2, "Khoang 4", 28, 2, 450_000m),
        new(3, "Khoang 6", 42, 3, 380_000m)
    ];

    public static async Task SeedAsync(AppDbContext context, TimeProvider timeProvider)
    {
        await AddUpcomingTripsAsync(context, timeProvider);
        await AddMissingDiscountPoliciesAsync(context);
        await AddMissingEmployeesAsync(context);
        await context.SaveChangesAsync();
    }

    private static async Task AddUpcomingTripsAsync(AppDbContext context, TimeProvider timeProvider)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime.AddHours(VietnamUtcOffsetHours));
        var earliestUsefulDate = today.AddDays(MinimumDaysUntilNextDeparture);
        var newDepartureDate = today.AddDays(DaysUntilNewDeparture);
        var existingTrips = await context.ChuyenTau
            .Select(trip => new { trip.MaChuyenTau, trip.MacTau, trip.NgayKhoiHanh })
            .ToListAsync();

        foreach (var seed in Trips)
        {
            if (existingTrips.Any(trip => trip.MacTau == seed.TrainCode && trip.NgayKhoiHanh >= earliestUsefulDate))
            {
                continue;
            }

            var isFirstTrip = existingTrips.All(trip => trip.MaChuyenTau != seed.TrainCode);
            var tripId = isFirstTrip
                ? seed.TrainCode
                : string.Create(CultureInfo.InvariantCulture, $"{seed.TrainCode}-{newDepartureDate:yyMMdd}");
            context.ChuyenTau.Add(CreateTrip(tripId, seed, newDepartureDate));
        }
    }

    private static ChuyenTau CreateTrip(string tripId, TripSeed seed, DateOnly departureDate)
    {
        var trip = new ChuyenTau
        {
            MaChuyenTau = tripId,
            MacTau = seed.TrainCode,
            GaDi = seed.From,
            GaDen = seed.To,
            NgayKhoiHanh = departureDate,
            GioXuatPhat = seed.DepartureTime,
            TrangThaiChuyen = "Chưa khởi hành"
        };

        foreach (var carriageSeed in Carriages)
        {
            trip.DanhSachToaXe.Add(CreateCarriage(trip.MaChuyenTau, carriageSeed));
        }

        return trip;
    }

    private static ToaXe CreateCarriage(string tripId, CarriageSeed seed)
    {
        var carriage = new ToaXe
        {
            MaToa = $"{tripId}-{seed.Number:D2}",
            MaChuyenTau = tripId,
            SoToa = seed.Number,
            LoaiToa = seed.Type,
            SoLuongCho = seed.SeatCount
        };

        foreach (var seatNumber in Enumerable.Range(1, seed.SeatCount))
        {
            carriage.DanhSachChoNgoi.Add(new ChoNgoi
            {
                MaCho = $"{carriage.MaToa}-{seatNumber:D2}",
                MaToa = carriage.MaToa,
                SoCho = seatNumber,
                ViTriTang = $"T{(seatNumber - 1) % seed.TierCount + 1}",
                DonGiaGoc = seed.BasePrice,
                TrangThaiCho = TrangThaiCho.Trong
            });
        }

        return carriage;
    }

    private static async Task AddMissingDiscountPoliciesAsync(AppDbContext context)
    {
        var existingIds = await context.ChinhSachUuDai.Select(policy => policy.MaChinhSach).ToListAsync();
        ChinhSachUuDai[] policies =
        [
            CreatePolicy("CS-TOANVE", "Toàn vé", 0m),
            CreatePolicy("CS-SINHVIEN", "Sinh viên", 10m),
            CreatePolicy("CS-CAOTUOI", "Người cao tuổi", 15m),
            CreatePolicy("CS-TREEM", "Trẻ em", 25m)
        ];

        context.ChinhSachUuDai.AddRange(policies.Where(policy => !existingIds.Contains(policy.MaChinhSach)));
    }

    private static ChinhSachUuDai CreatePolicy(string id, string target, decimal discountRate) => new()
    {
        MaChinhSach = id,
        TenDoiTuong = target,
        TyLeGiamGia = discountRate,
        TrangThaiApDung = QuyTacUuDai.TrangThaiDangApDung
    };

    private static async Task AddMissingEmployeesAsync(AppDbContext context)
    {
        var existingIds = await context.NhanVien.Select(employee => employee.MaNhanVien).ToListAsync();
        NhanVien[] employees =
        [
            CreateEmployee("NV-BANVE", "Nhân viên bán vé demo", VaiTro.NhanVienBanVe, "banve"),
            CreateEmployee("NV-KETOAN", "Kế toán demo", VaiTro.KeToan, "ketoan"),
            CreateEmployee("NV-TRUCBAN", "Trực ban demo", VaiTro.TrucBan, "trucban")
        ];

        context.NhanVien.AddRange(employees.Where(employee => !existingIds.Contains(employee.MaNhanVien)));
    }

    private static NhanVien CreateEmployee(string id, string fullName, VaiTro role, string userName)
    {
        var employee = new NhanVien
        {
            MaNhanVien = id,
            HoTenNV = fullName,
            VaiTro = role,
            TrangThaiLamViec = QuyTacNhanVien.TrangThaiDangLamViec,
            TenDangNhap = userName,
            MatKhauHash = string.Empty
        };
        employee.MatKhauHash = new PasswordHasher<NhanVien>().HashPassword(employee, DemoPassword);

        return employee;
    }
}
