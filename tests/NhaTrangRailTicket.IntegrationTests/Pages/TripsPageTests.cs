using System.Net;
using System.Text.RegularExpressions;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using static NhaTrangRailTicket.IntegrationTests.Pages.WebTestSite;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

public partial class TripsPageTests
{
    [SqlServerFact]
    public async Task Seller_goes_from_search_to_carriages_to_seat_map()
    {
        await using var site = await StartAsync();
        using var client = await site.SignInAsync(VaiTro.NhanVienBanVe);

        var allTrips = await ReadTextAsync(await client.GetAsync("/trips"));
        Assert.Equal(["SE4", "SE1", "SE2", "SE6", "SE3", "SNT2", "SNT4", "SNT1"], TrainCodes(allTrips));

        var found = await ReadTextAsync(await client.GetAsync("/trips?gaDi=Nha+Trang&gaDen=&ngay=&mac=se2"));
        Assert.Equal(["SE2"], TrainCodes(found));
        Assert.DoesNotContain("id=\"doan-tau\"", found);

        var tripPage = await ReadTextAsync(await client.GetAsync(LinkEndingWith(found, "#doan-tau")));
        Assert.Contains("mac=se2", LinkEndingWith(tripPage, "#so-do-cho"));
        Assert.Equal(["1", "2", "3", "4", "5", "6", "7", "8"], CarriageNumber().Matches(tripPage).Select(match => match.Groups[1].Value));
        Assert.Contains("Trống 56/56 chỗ", tripPage);
        Assert.Contains("NML56", tripPage);
        Assert.Contains("Không bán chỗ", tripPage);
        Assert.DoesNotContain("toa=SE2-05", tripPage);
        Assert.DoesNotContain("id=\"so-do-cho\"", tripPage);

        var seatPage = await ReadTextAsync(await client.GetAsync("/trips?chuyen=SE2&toa=SE2-03"));
        Assert.Equal(["3", "2", "1"], TierHeading().Matches(seatPage).Select(match => match.Groups[1].Value));
        Assert.Equal(42, SeatItem().Count(seatPage));
        Assert.Contains("Giá gốc 380.000 đ mỗi chỗ.", seatPage);
        Assert.Equal(42, SelectableSeat().Count(seatPage));
    }

    [SqlServerFact]
    public async Task Unknown_input_is_ignored_and_other_roles_are_refused()
    {
        await using var site = await StartAsync();
        using var supervisor = await site.SignInAsync(VaiTro.TrucBan);

        Assert.Equal(8, TrainCodes(await supervisor.GetStringAsync("/trips?ngay=hom-nay&chuyen=KHONG-CO&toa=SE2-01")).Length);
        Assert.Contains("Không có chuyến nào khớp", await ReadTextAsync(await supervisor.GetAsync("/trips?mac=ZZ")));
        Assert.DoesNotContain("id=\"so-do-cho\"", await supervisor.GetStringAsync("/trips?chuyen=SE2&toa=SE4-01"));
        var viewOnlyMap = await supervisor.GetStringAsync("/trips?chuyen=SE2&toa=SE2-03");
        Assert.Equal(42, SeatItem().Count(viewOnlyMap));
        Assert.Equal(0, SelectableSeat().Count(viewOnlyMap));

        using var accountant = await site.SignInAsync(VaiTro.KeToan);
        var refused = await accountant.GetAsync("/trips");
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Contains("Bạn không có quyền mở trang này", await ReadTextAsync(refused));
    }

    private static string[] TrainCodes(string page) => [.. TrainCode().Matches(page).Select(match => match.Groups[1].Value)];

    private static string LinkEndingWith(string page, string anchor) =>
        Link().Matches(page).Select(match => match.Groups[1].Value).First(link => link.EndsWith(anchor, StringComparison.Ordinal));

    [GeneratedRegex("<th scope=\"row\"[^>]*>([^<]+)</th>")]
    private static partial Regex TrainCode();

    [GeneratedRegex("href=\"([^\"]+)\"")]
    private static partial Regex Link();

    [GeneratedRegex("<strong[^>]*>Toa ([0-9]+)</strong>")]
    private static partial Regex CarriageNumber();

    [GeneratedRegex("<h3[^>]*>Tầng ([0-9])</h3>")]
    private static partial Regex TierHeading();

    [GeneratedRegex("class=\"seat ")]
    private static partial Regex SeatItem();

    [GeneratedRegex("<button type=\"button\" class=\"seat ")]
    private static partial Regex SelectableSeat();
}
