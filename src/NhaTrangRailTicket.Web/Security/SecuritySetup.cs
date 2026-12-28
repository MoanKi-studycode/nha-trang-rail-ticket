using Microsoft.AspNetCore.Authentication.Cookies;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Web.Security;

public static class SecuritySetup
{
    private static readonly TimeSpan SessionDuration = TimeSpan.FromHours(8);

    public static IServiceCollection AddRailTicketSecurity(this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            options.Cookie.Name = "NhaTrangRailTicket.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.ExpireTimeSpan = SessionDuration;
            options.SlidingExpiration = true;
            options.LoginPath = AuthEndpoints.LoginPagePath;
            options.ReturnUrlParameter = AuthEndpoints.ReturnUrlParameter;
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.RequireSeller, policy => policy.RequireRole(nameof(VaiTro.NhanVienBanVe)))
            .AddPolicy(AuthorizationPolicies.RequireAccountant, policy => policy.RequireRole(nameof(VaiTro.KeToan)))
            .AddPolicy(
                AuthorizationPolicies.RequireSellerOrAccountant,
                policy => policy.RequireRole(nameof(VaiTro.NhanVienBanVe), nameof(VaiTro.KeToan)))
            .AddPolicy(
                AuthorizationPolicies.RequireSellerOrSupervisor,
                policy => policy.RequireRole(nameof(VaiTro.NhanVienBanVe), nameof(VaiTro.TrucBan)))
            .AddPolicy(AuthorizationPolicies.RequireSupervisor, policy => policy.RequireRole(nameof(VaiTro.TrucBan)));
        services.AddCascadingAuthenticationState();
        services.AddAntiforgery();
        services.AddScoped<ICurrentEmployeeAccessor, CurrentEmployeeAccessor>();

        return services;
    }
}
