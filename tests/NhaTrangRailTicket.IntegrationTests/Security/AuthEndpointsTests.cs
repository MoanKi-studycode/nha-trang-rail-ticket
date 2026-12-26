using System.Net;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Support;
using NhaTrangRailTicket.Web.Security;

namespace NhaTrangRailTicket.IntegrationTests.Security;

public class AuthEndpointsTests
{
    private const string TokenPath = "/test/token";
    private const string ProtectedPath = "/test/protected";
    private const string AuthCookieName = "NhaTrangRailTicket.Auth";

    private static readonly Dictionary<VaiTro, string> PolicyByRole = new()
    {
        [VaiTro.NhanVienBanVe] = AuthorizationPolicies.RequireSeller,
        [VaiTro.KeToan] = AuthorizationPolicies.RequireAccountant,
        [VaiTro.TrucBan] = AuthorizationPolicies.RequireSupervisor
    };

    [SqlServerFact]
    public async Task Each_role_reaches_only_its_own_area_until_logout()
    {
        await using var database = await CreateDatabaseWithAllRolesAsync();
        await using var app = await StartAsync(database);

        foreach (var (role, allowedPolicy) in PolicyByRole)
        {
            using var client = CreateClient(app);
            var login = await PostAsync(client, AuthEndpoints.LoginPath, Credentials(role, SampleEmployees.CorrectPassword, "/trips"));
            Assert.Equal("/trips", login.Headers.Location!.ToString());

            var cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"), value => value.StartsWith(AuthCookieName));
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);

            foreach (var policy in PolicyByRole.Values)
            {
                var expected = policy == allowedPolicy ? HttpStatusCode.OK : HttpStatusCode.Forbidden;
                Assert.Equal(expected, (await client.GetAsync($"{ProtectedPath}/{policy}")).StatusCode);
            }

            await PostAsync(client, AuthEndpoints.LogoutPath, []);
            await AssertRedirectedToLoginAsync(client, allowedPolicy);
        }
    }

    [SqlServerFact]
    public async Task Failed_login_reports_reason_and_does_not_sign_in()
    {
        await using var database = await CreateDatabaseWithAllRolesAsync();
        await using var app = await StartAsync(database);
        using var client = CreateClient(app);

        var response = await PostAsync(client, AuthEndpoints.LoginPath, Credentials(VaiTro.KeToan, SampleEmployees.WrongPassword, "/shifts"));

        Assert.Equal($"/login?error={LoginStatus.InvalidCredentials}&returnUrl=%2Fshifts", response.Headers.Location!.ToString());
        await AssertRedirectedToLoginAsync(client, AuthorizationPolicies.RequireAccountant);
    }

    [SqlServerFact]
    public async Task Login_ignores_external_return_url_and_requires_antiforgery_token()
    {
        await using var database = await CreateDatabaseWithAllRolesAsync();
        await using var app = await StartAsync(database);
        using var client = CreateClient(app);

        foreach (var externalUrl in new[] { "https://example.com", "//example.com", "/\\example.com" })
        {
            var response = await PostAsync(client, AuthEndpoints.LoginPath, Credentials(VaiTro.KeToan, SampleEmployees.CorrectPassword, externalUrl));
            Assert.Equal("/", response.Headers.Location!.ToString());
        }

        using var clientWithoutToken = CreateClient(app);
        var rejected = await clientWithoutToken.PostAsync(
            AuthEndpoints.LoginPath,
            new FormUrlEncodedContent(Credentials(VaiTro.KeToan, SampleEmployees.CorrectPassword, "/")));
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
    }

    private static async Task AssertRedirectedToLoginAsync(HttpClient client, string policy)
    {
        var response = await client.GetAsync($"{ProtectedPath}/{policy}");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(AuthEndpoints.LoginPagePath, new Uri(client.BaseAddress!, response.Headers.Location!).AbsolutePath);
    }

    private static Dictionary<string, string> Credentials(VaiTro role, string password, string returnUrl) => new()
    {
        ["userName"] = role.ToString(),
        ["password"] = password,
        ["returnUrl"] = returnUrl
    };

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string path, Dictionary<string, string> form)
    {
        var token = (await client.GetStringAsync(TokenPath)).Split('|');
        return await client.PostAsync(path, new FormUrlEncodedContent(form.Append(new(token[0], token[1]))));
    }

    private static HttpClient CreateClient(WebApplication app) =>
        new(new HttpClientHandler { AllowAutoRedirect = false, CookieContainer = new CookieContainer() })
        {
            BaseAddress = new Uri(app.Urls.Single())
        };

    private static async Task<TemporaryDatabase> CreateDatabaseWithAllRolesAsync()
    {
        var database = await TemporaryDatabase.CreateFromMigrationsAsync();
        await using var context = database.CreateContext();
        context.AddRange(Enum.GetValues<VaiTro>().Select(role => SampleEmployees.Create(role)));
        await context.SaveChangesAsync();
        return database;
    }

    private static async Task<WebApplication> StartAsync(TemporaryDatabase database)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Test" });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRailTicketServices(database, TimeProvider.System).AddRailTicketSecurity();

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();
        app.MapAuthEndpoints();
        app.MapGet(TokenPath, (IAntiforgery antiforgery, HttpContext context) =>
        {
            var tokens = antiforgery.GetAndStoreTokens(context);
            return $"{tokens.FormFieldName}|{tokens.RequestToken}";
        });
        foreach (var policy in PolicyByRole.Values)
        {
            app.MapGet($"{ProtectedPath}/{policy}", () => Results.Ok()).RequireAuthorization(policy);
        }

        await app.StartAsync();
        return app;
    }
}
