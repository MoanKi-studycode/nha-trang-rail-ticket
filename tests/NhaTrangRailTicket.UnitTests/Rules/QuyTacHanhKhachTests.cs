using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Rules;

public class QuyTacHanhKhachTests
{
    [Theory]
    [InlineData("Khach Mau", "CCCD", "GIAY-TO-MAU", true)]
    [InlineData(" ", "CCCD", "GIAY-TO-MAU", false)]
    [InlineData("Khach Mau", "", "GIAY-TO-MAU", false)]
    [InlineData("Khach Mau", "CCCD", " ", false)]
    public void Hanh_khach_phai_du_thong_tin_dinh_danh(string hoTen, string loaiGiayTo, string soGiayTo, bool ketQua)
    {
        var hanhKhach = new HanhKhach
        {
            MaHanhKhach = "HK01",
            HoTen = hoTen,
            LoaiGiayTo = loaiGiayTo,
            SoGiayTo_NgaySinh = soGiayTo
        };

        Assert.Equal(ketQua, QuyTacHanhKhach.DaDinhDanh(hanhKhach));
    }
}
