using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Rules;

public class QuyTacChoNgoiTests
{
    private static readonly DateTime ThoiDiem = new(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(TrangThaiCho.Trong, null, true)]
    [InlineData(TrangThaiCho.GiuTam, 1, false)]
    [InlineData(TrangThaiCho.GiuTam, 0, true)]
    [InlineData(TrangThaiCho.GiuTam, -1, true)]
    [InlineData(TrangThaiCho.GiuTam, null, false)]
    [InlineData(TrangThaiCho.DaBan, null, false)]
    [InlineData(TrangThaiCho.DaBan, -1, false)]
    public void Chi_giu_duoc_cho_trong_hoac_da_het_han(TrangThaiCho trangThai, int? soGiayConLai, bool ketQua)
    {
        var choNgoi = new ChoNgoi
        {
            MaCho = "CHO01",
            MaToa = "TOA01",
            SoCho = 1,
            ViTriTang = "T1",
            DonGiaGoc = 100_000,
            TrangThaiCho = trangThai,
            GiuTamHetHan = soGiayConLai is null ? null : ThoiDiem.AddSeconds(soGiayConLai.Value)
        };

        Assert.Equal(ketQua, QuyTacChoNgoi.CoTheGiu(choNgoi, ThoiDiem));
        Assert.Equal(trangThai == TrangThaiCho.GiuTam && soGiayConLai > 0, QuyTacChoNgoi.DangDuocGiu(choNgoi, ThoiDiem));
    }
}
