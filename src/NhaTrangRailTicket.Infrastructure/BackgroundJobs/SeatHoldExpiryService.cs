using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NhaTrangRailTicket.Application.Services;

namespace NhaTrangRailTicket.Infrastructure.BackgroundJobs;

internal sealed class SeatHoldExpiryService(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    ILogger<SeatHoldExpiryService> logger) : BackgroundService
{
    private static readonly TimeSpan ScanInterval = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(ScanInterval, timeProvider);
        do
        {
            await ReleaseExpiredSeatsAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ReleaseExpiredSeatsAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var releasedCount = await scope.ServiceProvider
                .GetRequiredService<ExpiredSeatReleaseService>()
                .ReleaseAllAsync(stoppingToken);
            if (releasedCount > 0)
            {
                logger.LogInformation("Đã nhả {ReleasedCount} chỗ quá hạn giữ.", releasedCount);
            }
        }
        catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Quét chỗ quá hạn thất bại, sẽ thử lại sau {ScanInterval}.", ScanInterval);
        }
    }
}
