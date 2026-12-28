using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Rules;

public class QuyTacBienBanTests
{
    [Theory]
    [InlineData(-0.01, false)]
    [InlineData(0, true)]
    [InlineData(100, true)]
    [InlineData(100.01, false)]
    public void Ty_le_nam_trong_khoang_0_den_100(double tyLe, bool ketQua) =>
        Assert.Equal(ketQua, QuyTacBienBan.TyLeHopLe((decimal)tyLe));

    [Theory]
    [InlineData(250_000, 0, 0)]
    [InlineData(250_000, 10, 25_000)]
    [InlineData(225_005, 10, 22_501)]
    [InlineData(225_004, 10, 22_500)]
    [InlineData(250_000, 100, 250_000)]
    [InlineData(100.5, 100, 100.5)]
    public void Tien_khau_tru_lam_tron_den_dong_va_khong_vuot_gia_ve(double thanhTien, double tyLe, double ketQua) =>
        Assert.Equal((decimal)ketQua, QuyTacBienBan.TinhTienKhauTru((decimal)thanhTien, (decimal)tyLe));

    [Theory]
    [InlineData(TrangThaiVe.DaIn, false, true)]
    [InlineData(TrangThaiVe.DaIn, true, false)]
    [InlineData(TrangThaiVe.GiuTam, false, false)]
    [InlineData(TrangThaiVe.PhoiHong, false, false)]
    [InlineData(TrangThaiVe.DaHuy, false, false)]
    public void Chi_lap_mot_bien_ban_cho_ve_da_in(TrangThaiVe trangThai, bool daCoBienBan, bool ketQua) =>
        Assert.Equal(ketQua, QuyTacBienBan.CoTheLap(trangThai, daCoBienBan));
}
