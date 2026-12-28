using System.Net;
using System.Text.RegularExpressions;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Pages.WebTestSite;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

public partial class ExchangesPageTests
{
    [SqlServerFact]
    public async Task Only_the_supervisor_gets_approval_buttons_and_status_follows_the_decision()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        var recordId = (await seats.SubmitAsync(await seats.SellTicketAsync(1), rate: 10)).MaBienBan;
        await using var site = await StartAsync(seats);
        using var seller = await site.SignInAsync(VaiTro.NhanVienBanVe);
        using var supervisor = await site.SignInAsync(VaiTro.TrucBan);

        var sellerPage = await ReadTextAsync(await seller.GetAsync("/exchanges"));
        Assert.Contains("Trả vé, chờ duyệt", sellerPage);
        Assert.Contains("Tìm vé", sellerPage);
        Assert.DoesNotContain("Duyệt, hoàn", sellerPage);
        Assert.DoesNotContain("Từ chối", sellerPage);

        var supervisorPage = await ReadTextAsync(await supervisor.GetAsync("/exchanges"));
        Assert.Contains("Duyệt, hoàn 225.000 đ", supervisorPage);
        Assert.Contains("Từ chối", supervisorPage);
        Assert.DoesNotContain("Tìm vé", supervisorPage);

        await seats.ApproveAsync(recordId);
        var approvedPage = await ReadTextAsync(await supervisor.GetAsync("/exchanges"));
        Assert.Contains("Trả vé, đã hoàn tiền", approvedPage);
        Assert.DoesNotContain("Duyệt, hoàn", approvedPage);

        using var accountant = await site.SignInAsync(VaiTro.KeToan);
        Assert.Equal(HttpStatusCode.Forbidden, (await accountant.GetAsync("/exchanges")).StatusCode);
    }

    [SqlServerFact]
    public async Task Exchange_can_be_approved_only_after_the_new_ticket_is_paid()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        var recordId = (await seats.SubmitAsync(await seats.SellTicketAsync(1), newTicketId: await seats.IssueHeldTicketAsync(2))).MaBienBan;
        await using var site = await StartAsync(seats);
        using var supervisor = await site.SignInAsync(VaiTro.TrucBan);

        var unpaidPage = await ReadTextAsync(await supervisor.GetAsync("/exchanges"));
        Assert.Contains("Chưa xác nhận thu tiền vé mới", unpaidPage);
        Assert.Contains("disabled", ApproveButton().Match(unpaidPage).Value);

        await seats.ConfirmPaymentAsync(recordId);
        var paidPage = await ReadTextAsync(await supervisor.GetAsync("/exchanges"));
        Assert.Contains("đã nhận tiền vé mới bằng Tiền mặt", paidPage);
        Assert.DoesNotContain("disabled", ApproveButton().Match(paidPage).Value);
    }

    [GeneratedRegex(@"<button[^>]*>\s*Duyệt, hoàn")]
    private static partial Regex ApproveButton();
}
