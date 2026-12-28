using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Infrastructure.Persistence.Seed;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Seats;
using NhaTrangRailTicket.IntegrationTests.Support;
using NhaTrangRailTicket.Web;
using NhaTrangRailTicket.Web.Security;

namespace NhaTrangRailTicket.IntegrationTests.Pages;

internal sealed partial class WebTestSite(WebApplication app, IAsyncDisposable? ownedDatabase) : IAsyncDisposable
{
    public static async Task<WebTestSite> StartAsync()
    {
        var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using (var context = database.CreateContext())
        {
            await DemoDataSeeder.SeedAsync(context, TimeProvider.System);
        }

        return await StartAsync(database, TimeProvider.System, database);
    }

    public static Task<WebTestSite> StartAsync(SeatTestContext seats) => StartAsync(seats.Database, seats.Clock, null);

    private static async Task<WebTestSite> StartAsync(TemporaryDatabase database, TimeProvider clock, IAsyncDisposable? ownedDatabase)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(WebPipeline).Assembly.GetName().Name,
            ContentRootPath = AppContext.BaseDirectory,
            EnvironmentName = "Test"
        });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRailTicketServices(database, clock).AddRailTicketWeb();

        var app = builder.Build();
        app.UseRailTicketWeb();
        await app.StartAsync();

        return new WebTestSite(app, ownedDatabase);
    }

    public HttpClient CreateClient() => new(new HttpClientHandler { CookieContainer = new CookieContainer() })
    {
        BaseAddress = new Uri(app.Urls.Single())
    };

    public async Task<HttpClient> SignInAsync(VaiTro role)
    {
        var client = CreateClient();
        var response = await SubmitLoginAsync(client, DemoUserName(role), DemoDataSeeder.DemoPassword);
        Assert.Equal("/", response.RequestMessage!.RequestUri!.AbsolutePath);

        return client;
    }

    public static Task<HttpResponseMessage> SubmitLoginAsync(HttpClient client, string userName, string password, string returnUrl = "/") =>
        SubmitFormAsync(
            client,
            $"{AuthEndpoints.LoginPagePath}?returnUrl={Uri.EscapeDataString(returnUrl)}",
            AuthEndpoints.LoginPath,
            new("userName", userName),
            new("password", password));

    public static async Task<HttpResponseMessage> SubmitFormAsync(
        HttpClient client,
        string pagePath,
        string action,
        params KeyValuePair<string, string>[] typedFields)
    {
        var page = await client.GetStringAsync(pagePath);
        var hiddenFields = HiddenInput().Matches(page).Select(match => KeyValuePair.Create(
            match.Groups["name"].Value,
            WebUtility.HtmlDecode(match.Groups["value"].Value)));

        return await client.PostAsync(action, new FormUrlEncodedContent(hiddenFields.Concat(typedFields)));
    }

    public static async Task<string> ReadTextAsync(HttpResponseMessage response) =>
        WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

    public static string DemoUserName(VaiTro role) => role switch
    {
        VaiTro.NhanVienBanVe => "banve",
        VaiTro.KeToan => "ketoan",
        _ => "trucban"
    };

    public async ValueTask DisposeAsync()
    {
        await app.DisposeAsync();
        if (ownedDatabase is not null)
        {
            await ownedDatabase.DisposeAsync();
        }
    }

    [GeneratedRegex("""<input type="hidden" name="(?<name>[^"]+)" value="(?<value>[^"]*)" */?>""")]
    private static partial Regex HiddenInput();
}
