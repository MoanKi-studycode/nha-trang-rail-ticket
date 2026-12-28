using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Rules;

public class QuyTacToaXeTests
{
    [Theory]
    [InlineData("NML", 56, "NML56, ngồi mềm điều hòa", true)]
    [InlineData("BnL", 42, "BnL42, nằm cứng khoang 6 điều hòa", true)]
    [InlineData("AnL", 28, "AnL28, nằm mềm khoang 4 điều hòa", true)]
    [InlineData("HC", 40, "HC, toa hàng ăn", false)]
    [InlineData("CV", 20, "CV, toa công vụ", false)]
    [InlineData("Khoang 4", 28, "Khoang 4", true)]
    public void Toa_duoc_mo_ta_bang_ky_hieu_va_ten_loai(string loaiToa, int soLuongCho, string moTa, bool coBanCho)
    {
        Assert.Equal(moTa, QuyTacToaXe.MoTa(loaiToa, soLuongCho));
        Assert.Equal(coBanCho, QuyTacToaXe.CoBanCho(loaiToa));
    }
}
