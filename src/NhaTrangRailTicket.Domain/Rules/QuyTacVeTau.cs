using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacVeTau
{
    public static bool DangChiemCho(TrangThaiVe trangThaiVe) =>
        trangThaiVe is TrangThaiVe.GiuTam or TrangThaiVe.DaIn;

    public static decimal TinhTienGiamGia(decimal giaVeGoc, decimal tyLeGiamGia)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(giaVeGoc);
        ArgumentOutOfRangeException.ThrowIfNegative(tyLeGiamGia);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(tyLeGiamGia, 100);

        return Math.Round(giaVeGoc * tyLeGiamGia / 100, 0, MidpointRounding.AwayFromZero);
    }

    public static decimal TinhThanhTien(decimal giaVeGoc, decimal tienGiamGia)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(giaVeGoc);
        ArgumentOutOfRangeException.ThrowIfNegative(tienGiamGia);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(tienGiamGia, giaVeGoc);

        return giaVeGoc - tienGiamGia;
    }
}
