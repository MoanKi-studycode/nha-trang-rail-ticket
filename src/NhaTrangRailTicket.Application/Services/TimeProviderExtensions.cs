namespace NhaTrangRailTicket.Application.Services;

internal static class TimeProviderExtensions
{
    public static DateTime GetUtcNowInSeconds(this TimeProvider timeProvider)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        return now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond));
    }
}
