using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Rules;

public class QuyTacCaTrucTests
{
    private static readonly DateTime GioBatDau = new(2026, 1, 1, 1, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(TrangThaiChotCa.DangMo, true)]
    [InlineData(TrangThaiChotCa.DaChotBanGiao, false)]
    public void Ca_da_chot_khoa_thay_doi_giao_dich(TrangThaiChotCa trangThai, bool ketQua) =>
        Assert.Equal(ketQua, QuyTacCaTruc.ChoPhepThayDoiGiaoDich(TaoCaTruc(trangThai)));

    [Fact]
    public void Ca_dang_mo_chua_co_ke_toan_va_gio_ket_thuc()
    {
        var caCoKeToan = TaoCaTruc(TrangThaiChotCa.DangMo);
        caCoKeToan.MaNV_KeToan = "NV02";
        var caCoGioKetThuc = TaoCaTruc(TrangThaiChotCa.DangMo);
        caCoGioKetThuc.GioKetThuc = GioBatDau.AddHours(8);

        Assert.True(QuyTacCaTruc.DangMoHopLe(TaoCaTruc(TrangThaiChotCa.DangMo)));
        Assert.False(QuyTacCaTruc.DangMoHopLe(caCoKeToan));
        Assert.False(QuyTacCaTruc.DangMoHopLe(caCoGioKetThuc));
    }

    private static CaTruc TaoCaTruc(TrangThaiChotCa trangThai) => new()
    {
        MaCaTruc = "CA01",
        MaNV_BanVe = "NV01",
        NgayTruc = new DateOnly(2026, 1, 1),
        TenCa = "Ca mau",
        GioBatDau = GioBatDau,
        TrangThaiChotCa = trangThai
    };
}
