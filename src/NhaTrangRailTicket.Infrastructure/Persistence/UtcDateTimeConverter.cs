using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace NhaTrangRailTicket.Infrastructure.Persistence;

internal sealed class UtcDateTimeConverter()
    : ValueConverter<DateTime, DateTime>(value => ToUtc(value), value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
{
    private static DateTime ToUtc(DateTime value) =>
        value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value;
}
