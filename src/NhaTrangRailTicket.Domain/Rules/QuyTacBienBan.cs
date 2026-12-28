using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacBienBan
{
    private const decimal TyLeToiThieu = 0;
    private const decimal TyLeToiDa = 100;

    public static bool TyLeHopLe(decimal tyLe) => tyLe is >= TyLeToiThieu and <= TyLeToiDa;

    public static decimal TinhTienKhauTru(decimal thanhTien, decimal tyLeKhauTru) =>
        QuyTacTienTe.TinhPhanTram(thanhTien, tyLeKhauTru);

    public static bool CoTheLap(TrangThaiVe trangThaiVe, bool daCoBienBan) =>
        trangThaiVe == TrangThaiVe.DaIn && !daCoBienBan;
}
