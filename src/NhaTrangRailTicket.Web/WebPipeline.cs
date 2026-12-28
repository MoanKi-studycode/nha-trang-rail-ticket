using NhaTrangRailTicket.Web.Components;
using NhaTrangRailTicket.Web.Components.Trips;
using NhaTrangRailTicket.Web.Security;
using NhaTrangRailTicket.Web.Tickets;

namespace NhaTrangRailTicket.Web;

public static class WebPipeline
{
    public static IServiceCollection AddRailTicketWeb(this IServiceCollection services)
    {
        services.AddRazorComponents().AddInteractiveServerComponents();
        services.AddHealthChecks();
        services.AddScoped<ReservedSeatStore>();

        return services.AddRailTicketSecurity();
    }

    public static WebApplication UseRailTicketWeb(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/status/{0}", createScopeForStatusCodePages: true);
        app.UseWhen(
            context => context.Request.Path == AuthEndpoints.LoginPath,
            login => login.UseStatusCodePages(context =>
            {
                context.HttpContext.Response.Redirect(AuthEndpoints.ExpiredFormUrl);
                return Task.CompletedTask;
            }));
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();

        app.MapHealthChecks("/healthz");
        app.MapAuthEndpoints();
        app.MapBoardingPassEndpoints();
        app.MapStaticAssets();
        app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

        return app;
    }
}
