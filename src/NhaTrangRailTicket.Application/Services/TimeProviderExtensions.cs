namespace NhaTrangRailTicket.Application.Services;

internal static class TimeProviderExtensions
{
    private static readonly TimeSpan VietnamUtcOffset = TimeSpan.FromHours(7);

    public static DateTime GetUtcNowInSeconds(this TimeProvider timeProvider)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        return now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond));
    }

    public static DateOnly GetVietnamToday(this TimeProvider timeProvider) =>
        DateOnly.FromDateTime(ToVietnamTime(timeProvider.GetUtcNow().UtcDateTime));

    public static DateTime ToVietnamTime(DateTime utcTime) => utcTime.Add(VietnamUtcOffset);
}
