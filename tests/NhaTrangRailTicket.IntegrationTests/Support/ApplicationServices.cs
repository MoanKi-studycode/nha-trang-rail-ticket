using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application;
using NhaTrangRailTicket.Infrastructure;
using NhaTrangRailTicket.IntegrationTests.Persistence;

namespace NhaTrangRailTicket.IntegrationTests.Support;

public static class ApplicationServices
{
    public static IServiceCollection AddRailTicketServices(
        this IServiceCollection services,
        TemporaryDatabase database,
        TimeProvider timeProvider)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("ConnectionStrings:DefaultConnection", database.ConnectionString)])
            .Build();

        return services
            .AddLogging()
            .AddSingleton(timeProvider)
            .AddApplication()
            .AddInfrastructure(configuration);
    }
}
