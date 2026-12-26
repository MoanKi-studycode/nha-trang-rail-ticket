using System.Globalization;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Pricing;

public class PricingServiceTests
{
    [Theory]
    [InlineData("Toàn vé", 0, 0, 450_000)]
    [InlineData("Sinh viên", 10, 45_000, 405_000)]
    [InlineData("Người cao tuổi", 15, 67_500, 382_500)]
    [InlineData("Trẻ em", 25, 112_500, 337_500)]
    public void Each_discount_level_gives_expected_price(string target, int rate, int discount, int total) =>
        Assert.Equal(
            new TicketPrice(450_000, discount, total),
            PricingService.Calculate(CreateSeat(450_000), CreatePolicy(target, rate)));

    [Theory]
    [InlineData("250004", "10", "25000", "225004")]
    [InlineData("250005", "10", "25001", "225004")]
    [InlineData("250015", "10", "25002", "225013")]
    [InlineData("250006", "10", "25001", "225005")]
    [InlineData("333333", "12.5", "41667", "291666")]
    [InlineData("0", "25", "0", "0")]
    public void Discount_is_rounded_to_whole_dong_with_half_up(string basePrice, string rate, string discount, string total) =>
        Assert.Equal(
            new TicketPrice(Parse(basePrice), Parse(discount), Parse(total)),
            PricingService.Calculate(Parse(basePrice), Parse(rate)));

    [Fact]
    public void Inactive_policy_is_rejected()
    {
        var exception = Assert.Throws<BusinessRuleException>(() =>
            PricingService.Calculate(CreateSeat(450_000), CreatePolicy("Sinh viên", 10, "Ngừng áp dụng")));

        Assert.Equal(BusinessError.DiscountPolicyNotActive, exception.Error);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(100, -1)]
    [InlineData(100, 101)]
    public void Invalid_amounts_are_rejected(int basePrice, int rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PricingService.Calculate(basePrice, rate));

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    private static ChoNgoi CreateSeat(decimal basePrice) => new()
    {
        MaCho = "CHO01",
        MaToa = "TOA01",
        SoCho = 1,
        ViTriTang = "T1",
        DonGiaGoc = basePrice,
        TrangThaiCho = TrangThaiCho.GiuTam
    };

    private static ChinhSachUuDai CreatePolicy(string target, decimal rate, string status = QuyTacUuDai.TrangThaiDangApDung) => new()
    {
        MaChinhSach = "UD01",
        TenDoiTuong = target,
        TyLeGiamGia = rate,
        TrangThaiApDung = status
    };
}
