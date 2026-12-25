using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.IntegrationTests.Persistence;

public class PersistenceTests
{
    private const int DuplicateKeyInUniqueIndex = 2601;
    private static readonly DateTime ThoiDiem = new(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);

    [SqlServerFact]
    public async Task Model_has_no_changes_missing_from_migration()
    {
        await using var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using var context = database.CreateContext();

        Assert.False(context.Database.HasPendingModelChanges());
        Assert.Single(context.Database.GetMigrations());
    }

    [SqlServerFact]
    public async Task Seat_allows_only_one_active_ticket()
    {
        await using var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using (var context = database.CreateContext())
        {
            AddTicketDependencies(context);
            context.Add(CreateTicket("VE01", TrangThaiVe.DaHuy));
            context.Add(CreateTicket("VE02", TrangThaiVe.PhoiHong));
            context.Add(CreateTicket("VE03", TrangThaiVe.GiuTam));
            await context.SaveChangesAsync();
        }

        await using var secondCounter = database.CreateContext();
        secondCounter.Add(CreateTicket("VE04", TrangThaiVe.DaIn));

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => secondCounter.SaveChangesAsync());
        Assert.Equal(DuplicateKeyInUniqueIndex, Assert.IsType<SqlException>(exception.InnerException).Number);
    }

    [SqlServerFact]
    public async Task Values_survive_round_trip_and_stale_row_version_is_rejected()
    {
        await using var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using (var context = database.CreateContext())
        {
            AddTicketDependencies(context);
            await context.SaveChangesAsync();
        }

        await using var firstCounter = database.CreateContext();
        await using var secondCounter = database.CreateContext();
        var firstSeat = await firstCounter.ChoNgoi.SingleAsync(seat => seat.TrangThaiCho == TrangThaiCho.GiuTam);
        var secondSeat = await secondCounter.ChoNgoi.SingleAsync();

        Assert.Equal(ThoiDiem, firstSeat.GiuTamHetHan);
        Assert.Equal(DateTimeKind.Utc, firstSeat.GiuTamHetHan!.Value.Kind);

        firstSeat.TrangThaiCho = TrangThaiCho.DaBan;
        await firstCounter.SaveChangesAsync();
        secondSeat.TrangThaiCho = TrangThaiCho.Trong;

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => secondCounter.SaveChangesAsync());
    }

    private static void AddTicketDependencies(DbContext context) => context.AddRange(
        new ChuyenTau
        {
            MaChuyenTau = "CT01",
            MacTau = "SE2",
            GaDi = "Nha Trang",
            GaDen = "Ga mau",
            NgayKhoiHanh = new DateOnly(2026, 1, 2),
            GioXuatPhat = new TimeOnly(7, 30),
            TrangThaiChuyen = "Mau"
        },
        new ToaXe { MaToa = "TOA01", MaChuyenTau = "CT01", SoToa = 1, LoaiToa = "Khoang 4", SoLuongCho = 1 },
        new ChoNgoi
        {
            MaCho = "CHO01",
            MaToa = "TOA01",
            SoCho = 1,
            ViTriTang = "T1",
            DonGiaGoc = 500_000,
            TrangThaiCho = TrangThaiCho.GiuTam,
            GiuTamHetHan = ThoiDiem
        },
        new ChinhSachUuDai { MaChinhSach = "UD01", TenDoiTuong = "Toàn vé", TyLeGiamGia = 0, TrangThaiApDung = "Mau" },
        new HanhKhach { MaHanhKhach = "HK01", HoTen = "Khach Mau", LoaiGiayTo = "CCCD", SoGiayTo_NgaySinh = "GIAY-TO-MAU" },
        new NhanVien
        {
            MaNhanVien = "NV01",
            HoTenNV = "Nhan Vien Mau",
            VaiTro = VaiTro.NhanVienBanVe,
            TrangThaiLamViec = "Mau",
            TenDangNhap = "nhanvien.mau",
            MatKhauHash = "khong-phai-mat-khau"
        });

    private static VeTau CreateTicket(string maVe, TrangThaiVe trangThai) => new()
    {
        MaVe = maVe,
        MaChinhSach = "UD01",
        MaCho = "CHO01",
        MaChuyenTau = "CT01",
        MaHanhKhach = "HK01",
        MaNhanVien = "NV01",
        MaDatCho = "DC01",
        ChuoiQRCode = maVe,
        GiaVeGoc = 500_000,
        TienGiamGia = 0,
        ThanhTien = 500_000,
        NgayGioLap = ThoiDiem,
        TrangThaiVe = trangThai
    };
}
