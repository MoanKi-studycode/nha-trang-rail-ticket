namespace NhaTrangRailTicket.Application.Services;

public static class TimeProviderExtensions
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

    public static (DateTime Start, DateTime End) GetUtcRangeOfVietnamDay(DateOnly date)
    {
        var start = date.ToDateTime(TimeOnly.MinValue);
        return (ToUtcTime(start), ToUtcTime(start.AddDays(1)));
    }

    private static DateTime ToUtcTime(DateTime vietnamTime) => vietnamTime.Subtract(VietnamUtcOffset);
}
