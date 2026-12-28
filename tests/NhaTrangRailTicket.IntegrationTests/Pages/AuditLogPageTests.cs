using System.Net;
using System.Text.RegularExpressions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Pages.WebTestSite;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

public partial class AuditLogPageTests
{
    [SqlServerFact]
    public async Task Supervisor_reads_every_recorded_action_in_plain_vietnamese()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        var returnedId = await seats.SellTicketAsync(1);
        var rejectedId = await seats.SellTicketAsync(2);
        var exchangedId = await seats.SellTicketAsync(3);
        var damagedId = await seats.SellTicketAsync(4);
        var newTicketId = await seats.IssueHeldTicketAsync(5);
        var approved = await seats.SubmitAsync(returnedId);
        var rejected = await seats.SubmitAsync(rejectedId);
        var exchange = await seats.SubmitAsync(exchangedId, newTicketId: newTicketId);
        await seats.ConfirmPaymentAsync(exchange.MaBienBan, PhuongThucTT.POS);
        await seats.ApproveAsync(approved.MaBienBan);
        await seats.RejectAsync(rejected.MaBienBan);
        await seats.UseAsync((DamagedTicketService service) => service.ReplaceAsync(damagedId, "Rách phôi"));

        await using var site = await StartAsync(seats);
        using var supervisor = await site.SignInAsync(VaiTro.TrucBan);
        var page = await ReadTextAsync(await supervisor.GetAsync("/audit-log"));

        Assert.Equal(
            [damagedId, rejected.MaBienBan, approved.MaBienBan, exchange.MaBienBan],
            Row().Matches(page).Select(match => match.Groups[1].Value));
        foreach (var text in new[] { "Chờ duyệt", "Đã hoàn tiền", "25.000 đ", "225.000 đ", "10%", "Thiếu giấy tờ", "Phôi hỏng", "Rách phôi", "POS", "Lý do từ chối" })
        {
            Assert.Contains($">{text}<", page);
        }

        var filtered = await ReadTextAsync(await supervisor.GetAsync($"/audit-log?hanhDong={Uri.EscapeDataString("Duyệt biên bản")}"));
        Assert.Equal([approved.MaBienBan], Row().Matches(filtered).Select(match => match.Groups[1].Value));
        Assert.Contains("Không có dòng nhật ký nào khớp", await ReadTextAsync(await supervisor.GetAsync("/audit-log?ngay=2020-01-01")));
        Assert.Equal(HttpStatusCode.OK, (await supervisor.GetAsync("/audit-log?trang=abc&ngay=sai")).StatusCode);

        foreach (var role in new[] { VaiTro.NhanVienBanVe, VaiTro.KeToan })
        {
            using var client = await site.SignInAsync(role);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/audit-log")).StatusCode);
        }
    }

    [SqlServerFact]
    public async Task Search_uses_vietnam_days_and_pages_through_old_entries()
    {
        await using var seats = await SeatTestContext.CreateAsync(VaiTro.TrucBan);
        await using (var context = seats.CreateDbContext())
        {
            context.AddRange(Enumerable.Range(0, AuditLogQueryService.PageSize).Select(index => CreateEntry($"BB-{index:00}", new DateTime(2026, 1, 1, 17, 0, 0))));
            context.Add(CreateEntry("BB-CUOI-NGAY", new DateTime(2026, 1, 1, 16, 59, 59)));
            await context.SaveChangesAsync();
        }

        var firstPage = await SearchAsync(seats, new AuditLogSearch());
        var secondPage = await SearchAsync(seats, new AuditLogSearch(Trang: 2));
        Assert.Equal((AuditLogQueryService.PageSize, true), (firstPage.Entries.Count, firstPage.CoTrangSau));
        Assert.Equal((1, false), (secondPage.Entries.Count, secondPage.CoTrangSau));
        Assert.Empty((await SearchAsync(seats, new AuditLogSearch(Trang: int.MaxValue))).Entries);
        Assert.Equal(1, (await SearchAsync(seats, new AuditLogSearch(Trang: -5))).Trang);

        Assert.Equal("BB-CUOI-NGAY", Assert.Single((await SearchAsync(seats, new AuditLogSearch(Ngay: new DateOnly(2026, 1, 1)))).Entries).KhoaBanGhi);
        Assert.Equal(AuditLogQueryService.PageSize, (await SearchAsync(seats, new AuditLogSearch(Ngay: new DateOnly(2026, 1, 2)))).Entries.Count);
        Assert.NotEmpty((await SearchAsync(seats, new AuditLogSearch(Ngay: DateOnly.MinValue))).Entries);
        Assert.NotEmpty((await SearchAsync(seats, new AuditLogSearch(Ngay: DateOnly.MaxValue))).Entries);
        Assert.Equal("BB-07", Assert.Single((await SearchAsync(seats, new AuditLogSearch(KhoaBanGhi: " bb-07 "))).Entries).KhoaBanGhi);

        seats.Employee.SignInAsSeller();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => SearchAsync(seats, new AuditLogSearch()));
    }

    private static NhatKyHeThong CreateEntry(string recordId, DateTime time) => new()
    {
        ThoiGian = time,
        HanhDong = "Từ chối biên bản",
        TenBang = "BIENBAN_DOITRA",
        KhoaBanGhi = recordId
    };

    private static Task<AuditLogPage> SearchAsync(SeatTestContext seats, AuditLogSearch search) =>
        seats.UseAsync((AuditLogQueryService service) => service.SearchAsync(search));

    [GeneratedRegex("<span class=\"record\"[^>]*>([^<]+)</span>")]
    private static partial Regex Row();
}
