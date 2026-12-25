using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Rules;

public class QuyTacVeTauTests
{
    [Theory]
    [InlineData(TrangThaiVe.GiuTam, true)]
    [InlineData(TrangThaiVe.DaIn, true)]
    [InlineData(TrangThaiVe.PhoiHong, false)]
    [InlineData(TrangThaiVe.DaHuy, false)]
    public void Chi_ve_giu_tam_hoac_da_in_chiem_cho(TrangThaiVe trangThai, bool ketQua) =>
        Assert.Equal(ketQua, QuyTacVeTau.DangChiemCho(trangThai));

    [Theory]
    [InlineData(500_000, 0, 500_000)]
    [InlineData(500_000, 125_000, 375_000)]
    [InlineData(500_000, 500_000, 0)]
    public void Thanh_tien_bang_gia_goc_tru_giam_gia(int giaVeGoc, int tienGiamGia, int thanhTien) =>
        Assert.Equal(thanhTien, QuyTacVeTau.TinhThanhTien(giaVeGoc, tienGiamGia));

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(100, -1)]
    [InlineData(100, 101)]
    public void Tu_choi_so_tien_khong_hop_le(int giaVeGoc, int tienGiamGia) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => QuyTacVeTau.TinhThanhTien(giaVeGoc, tienGiamGia));
}
