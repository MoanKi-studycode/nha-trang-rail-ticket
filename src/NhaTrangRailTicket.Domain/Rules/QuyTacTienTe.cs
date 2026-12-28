namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacTienTe
{
    public static decimal TinhPhanTram(decimal soTien, decimal tyLe)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(soTien);
        ArgumentOutOfRangeException.ThrowIfNegative(tyLe);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(tyLe, 100);

        return Math.Min(soTien, Math.Round(soTien * tyLe / 100, 0, MidpointRounding.AwayFromZero));
    }
}
