using System.Net;
using System.Text.RegularExpressions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Pages.WebTestSite;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

public partial class ShiftsPageTests
{
    [SqlServerFact]
    public async Task Shift_page_shows_dong_amounts_that_match_the_payments()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        var shiftId = await seats.UseAsync((ShiftService service) => service.OpenAsync(new OpenShiftRequest("Ca chiều")));
        var returnedTicket = await seats.SellTicketAsync(1);
        await seats.SellTicketAsync(2);
        await seats.SellTicketAsync(3, PhuongThucTT.POS, SalesScenario.StudentFare);
        var record = await seats.SubmitAsync(returnedTicket, rate: 10);
        await seats.ApproveAsync(record.MaBienBan);
        await using var site = await StartAsync(seats);
        using var accountant = await site.SignInAsync(VaiTro.KeToan);

        var page = await ReadTextAsync(await accountant.GetAsync("/shifts"));

        Assert.Equal(
            ["500.000 đ", "0 đ", "225.000 đ", "725.000 đ", "500.000 đ", "225.000 đ", "275.000 đ", "0"],
            SettlementAmount().Matches(page).Select(match => match.Groups[1].Value));
        Assert.Equal(["250.000 đ", "250.000 đ", "225.000 đ"], PaymentAmount().Matches(page).Select(match => match.Groups[1].Value).Order().Reverse());
        Assert.Contains("15:00 01/01/2026", page);
        Assert.Contains("Chốt ca", page);
        Assert.DoesNotContain("Vé đã bán trong ca", page);

        using var seller = await site.SignInAsync(VaiTro.NhanVienBanVe);
        var sellerPage = await ReadTextAsync(await seller.GetAsync($"/shifts?ca={shiftId}"));
        Assert.Contains("725.000 đ", sellerPage);
        Assert.DoesNotContain("Chốt ca", sellerPage);
        Assert.DoesNotContain("Mở ca</button>", sellerPage);
        Assert.Contains("2 vé còn hiệu lực, 1 vé đã hủy hoặc hỏng phôi.", sellerPage);
        Assert.Equal(2, ReprintLink().Count(sellerPage));
        Assert.DoesNotContain($"/boarding-passes?ve={returnedTicket}", sellerPage);
    }

    [SqlServerFact]
    public async Task Seller_without_open_shift_is_asked_to_open_one()
    {
        await using var site = await StartAsync();
        using var seller = await site.SignInAsync(VaiTro.NhanVienBanVe);
        Assert.Contains("Mở ca</button>", await ReadTextAsync(await seller.GetAsync("/shifts")));
        Assert.Contains("Không tìm thấy ca trực này", await ReadTextAsync(await seller.GetAsync("/shifts?ca=KHONG-CO")));

        using var accountant = await site.SignInAsync(VaiTro.KeToan);
        var accountantPage = await ReadTextAsync(await accountant.GetAsync("/shifts"));
        Assert.Contains("Chưa có ca trực nào", accountantPage);
        Assert.DoesNotContain("Mở ca</button>", accountantPage);

        using var supervisor = await site.SignInAsync(VaiTro.TrucBan);
        Assert.Equal(HttpStatusCode.Forbidden, (await supervisor.GetAsync("/shifts")).StatusCode);
    }

    [GeneratedRegex("<tr[^>]*><th scope=\"row\"[^>]*>[^<]+</th><td[^>]*>([^<]+)</td></tr>")]
    private static partial Regex SettlementAmount();

    [GeneratedRegex("href=\"/boarding-passes\\?ve=")]
    private static partial Regex ReprintLink();

    [GeneratedRegex("<td class=\"amount\"[^>]*>([^<]+)</td>")]
    private static partial Regex PaymentAmount();
}
