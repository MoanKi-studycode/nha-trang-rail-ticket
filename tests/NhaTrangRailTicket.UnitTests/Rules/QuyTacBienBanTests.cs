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
    [InlineData(TrangThaiVe.DaIn, false, true)]
    [InlineData(TrangThaiVe.DaIn, true, false)]
    [InlineData(TrangThaiVe.GiuTam, false, false)]
    [InlineData(TrangThaiVe.PhoiHong, false, false)]
    [InlineData(TrangThaiVe.DaHuy, false, false)]
    public void Chi_lap_mot_bien_ban_cho_ve_da_in(TrangThaiVe trangThai, bool daCoBienBan, bool ketQua) =>
        Assert.Equal(ketQua, QuyTacBienBan.CoTheLap(trangThai, daCoBienBan));
}
