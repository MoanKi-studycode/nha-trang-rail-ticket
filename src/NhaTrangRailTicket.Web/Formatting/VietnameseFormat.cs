using System.Globalization;
using NhaTrangRailTicket.Application.Services;

namespace NhaTrangRailTicket.Web.Formatting;

public static class VietnameseFormat
{
    private static readonly NumberFormatInfo Numbers = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

    public static string Money(decimal amount) => amount.ToString("#,##0", Numbers) + " đ";

    public static string Percent(decimal rate) => rate.ToString("0.##", Numbers) + "%";

    public static string Date(DateOnly date) => date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string LocalTime(DateTime utcTime) =>
        TimeProviderExtensions.ToVietnamTime(utcTime).ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string Time(TimeOnly time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);
}
