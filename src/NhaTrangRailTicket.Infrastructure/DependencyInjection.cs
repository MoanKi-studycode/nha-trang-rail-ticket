using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Infrastructure.BackgroundJobs;
using NhaTrangRailTicket.Infrastructure.Integrations;
using NhaTrangRailTicket.Infrastructure.Pdf;
using NhaTrangRailTicket.Infrastructure.Persistence;
using NhaTrangRailTicket.Infrastructure.Persistence.Seed;
using NhaTrangRailTicket.Infrastructure.Security;

namespace NhaTrangRailTicket.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddSingleton<IAppDbContextFactory, AppDbContextFactory>();
        services.AddSingleton<IPasswordVerifier, PasswordVerifier>();
        services.AddSingleton<IActiveSeatConflictDetector, ActiveSeatConflictDetector>();
        services.AddSingleton<IPaymentGateway, MockPaymentGateway>();
        services.AddSingleton<IInvoiceService, MockInvoiceService>();
        services.AddSingleton<IQrCodeRenderer, SvgQrCodeRenderer>();
        services.AddSingleton<ITicketPdfGenerator, QuestPdfTicketGenerator>();
        services.AddHostedService<SeatHoldExpiryService>();

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    public static async Task SeedDemoDataAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await DemoDataSeeder.SeedAsync(
            scope.ServiceProvider.GetRequiredService<AppDbContext>(),
            scope.ServiceProvider.GetRequiredService<TimeProvider>());
    }
}
