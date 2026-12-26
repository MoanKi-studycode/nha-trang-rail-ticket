using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NhaTrangRailTicket.Application.Services;

namespace NhaTrangRailTicket.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<SeatStateNotifier>();
        services.AddScoped<AuthService>();
        services.AddScoped<SeatReservationService>();
        services.AddScoped<ExpiredSeatReleaseService>();

        return services;
    }
}
