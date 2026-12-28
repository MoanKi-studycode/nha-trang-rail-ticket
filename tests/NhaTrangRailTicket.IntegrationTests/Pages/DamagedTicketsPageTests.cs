using System.Net;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using static NhaTrangRailTicket.IntegrationTests.Pages.WebTestSite;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

public class DamagedTicketsPageTests
{
    [SqlServerFact]
    public async Task Only_supervisor_opens_the_damaged_ticket_page()
    {
        await using var site = await StartAsync();
        using var supervisor = await site.SignInAsync(VaiTro.TrucBan);
        Assert.Contains("Tìm vé</button>", await ReadTextAsync(await supervisor.GetAsync("/damaged-tickets")));

        foreach (var role in new[] { VaiTro.NhanVienBanVe, VaiTro.KeToan })
        {
            using var client = await site.SignInAsync(role);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/damaged-tickets")).StatusCode);
        }
    }
}
