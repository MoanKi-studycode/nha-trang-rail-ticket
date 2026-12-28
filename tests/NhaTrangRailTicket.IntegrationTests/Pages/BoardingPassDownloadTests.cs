using System.Net;
using System.Text;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using NhaTrangRailTicket.Web.Tickets;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

public class BoardingPassDownloadTests
{
    [SqlServerFact]
    public async Task Only_the_seller_downloads_paid_tickets_as_pdf()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        string[] soldTickets = [await seats.SellTicketAsync(1), await seats.SellTicketAsync(2)];
        var heldTicket = await seats.IssueHeldTicketAsync(3);
        await using var site = await WebTestSite.StartAsync(seats);
        using var seller = await site.SignInAsync(VaiTro.NhanVienBanVe);

        var download = await seller.GetAsync(BoardingPassEndpoints.BuildUrl(soldTickets));

        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal($"the-len-tau-{soldTickets[0]}.pdf", download.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(await download.Content.ReadAsByteArrayAsync(), 0, 4));
        Assert.Equal(HttpStatusCode.NotFound, (await seller.GetAsync(BoardingPassEndpoints.BuildUrl([heldTicket]))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await seller.GetAsync(BoardingPassEndpoints.BuildUrl([]))).StatusCode);

        using var accountant = await site.SignInAsync(VaiTro.KeToan);
        Assert.Equal(HttpStatusCode.Forbidden, (await accountant.GetAsync(BoardingPassEndpoints.BuildUrl(soldTickets))).StatusCode);
    }
}
