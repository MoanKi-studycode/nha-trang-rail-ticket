using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Rules;

public class QuyTacChuyenTauTests
{
    private static readonly DateTime GioChay = new(2026, 1, 2, 5, 30, 0);

    [Theory]
    [InlineData(-86_400, false)]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(86_400, true)]
    public void Da_khoi_hanh_tinh_tu_dung_gio_xuat_phat(int soGiaySoVoiGioChay, bool ketQua)
    {
        var chuyenTau = new ChuyenTau
        {
            MaChuyenTau = "SE2",
            MacTau = "SE2",
            GaDi = "Nha Trang",
            GaDen = "Hà Nội",
            NgayKhoiHanh = DateOnly.FromDateTime(GioChay),
            GioXuatPhat = TimeOnly.FromDateTime(GioChay),
            TrangThaiChuyen = "Mẫu"
        };

        Assert.Equal(ketQua, QuyTacChuyenTau.DaKhoiHanh(chuyenTau, GioChay.AddSeconds(soGiaySoVoiGioChay)));
    }
}
