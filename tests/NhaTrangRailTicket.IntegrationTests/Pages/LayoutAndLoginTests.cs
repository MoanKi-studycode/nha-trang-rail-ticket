using System.Net;
using System.Text.RegularExpressions;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.Web.Security;
using static NhaTrangRailTicket.IntegrationTests.Pages.WebTestSite;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

public partial class LayoutAndLoginTests
{
    private static readonly Dictionary<VaiTro, string[]> ExpectedMenu = new()
    {
        [VaiTro.NhanVienBanVe] = ["/trips", "/exchanges", "/shifts"],
        [VaiTro.TrucBan] = ["/trips", "/exchanges", "/damaged-tickets", "/audit-log"],
        [VaiTro.KeToan] = ["/shifts"]
    };

    [SqlServerFact]
    public async Task Each_role_sees_only_its_menu_until_logout()
    {
        await using var site = await StartAsync();

        foreach (var (role, expectedPaths) in ExpectedMenu)
        {
            using var client = await site.SignInAsync(role);
            var home = await client.GetStringAsync("/");
            var navigation = home[home.IndexOf("<nav", StringComparison.Ordinal)..home.IndexOf("</nav>", StringComparison.Ordinal)];

            Assert.Equal(expectedPaths, MenuLink().Matches(navigation).Select(match => match.Groups[1].Value));

            await SubmitFormAsync(client, "/", AuthEndpoints.LogoutPath);
            Assert.Equal(AuthEndpoints.LoginPagePath, (await client.GetAsync("/")).RequestMessage!.RequestUri!.AbsolutePath);
        }
    }

    [SqlServerFact]
    public async Task Anonymous_visitor_is_sent_to_login_and_told_why_it_failed()
    {
        await using var site = await StartAsync();
        using var client = site.CreateClient();

        var firstVisit = await client.GetAsync("/");
        Assert.Equal(AuthEndpoints.LoginPagePath, firstVisit.RequestMessage!.RequestUri!.AbsolutePath);
        Assert.DoesNotContain("<nav", await ReadTextAsync(firstVisit));

        var rejected = await SubmitLoginAsync(client, DemoUserName(VaiTro.KeToan), "sai-mat-khau", "/?tu=ca-truc");
        Assert.Contains("Tên đăng nhập hoặc mật khẩu không đúng", await ReadTextAsync(rejected));
        Assert.Contains("value=\"/?tu=ca-truc\"", await ReadTextAsync(rejected));

        for (var attempt = 0; attempt < 5; attempt++)
        {
            rejected = await SubmitLoginAsync(client, DemoUserName(VaiTro.KeToan), "sai-mat-khau");
        }

        Assert.Contains("Tài khoản đang bị khóa", await ReadTextAsync(rejected));
    }

    [SqlServerFact]
    public async Task Problems_are_explained_in_vietnamese()
    {
        await using var site = await StartAsync();
        using var client = site.CreateClient();

        var missingPage = await client.GetAsync("/khong-co-trang-nay");
        Assert.Equal(HttpStatusCode.NotFound, missingPage.StatusCode);
        Assert.Contains("Không tìm thấy trang", await ReadTextAsync(missingPage));

        var expiredForm = await client.PostAsync(AuthEndpoints.LoginPath, new FormUrlEncodedContent([new("userName", "banve")]));
        Assert.Contains("Trang đăng nhập đã mở quá lâu", await ReadTextAsync(expiredForm));

        Assert.DoesNotContain("role=\"alert\"", await client.GetStringAsync("/login?error=khong-ro"));
        Assert.Equal("Healthy", await client.GetStringAsync("/healthz"));
        foreach (var asset in new[] { "/app.css", "/favicon.svg", "/_framework/blazor.web.js" })
        {
            Assert.True((await client.GetAsync(asset)).IsSuccessStatusCode, asset);
        }
    }

    [GeneratedRegex("href=\"([^\"]+)\"")]
    private static partial Regex MenuLink();
}
