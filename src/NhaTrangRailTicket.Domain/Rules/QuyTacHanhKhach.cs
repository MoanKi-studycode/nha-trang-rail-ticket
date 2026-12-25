using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacHanhKhach
{
    public static bool DaDinhDanh(HanhKhach hanhKhach) =>
        !string.IsNullOrWhiteSpace(hanhKhach.HoTen)
        && !string.IsNullOrWhiteSpace(hanhKhach.LoaiGiayTo)
        && !string.IsNullOrWhiteSpace(hanhKhach.SoGiayTo_NgaySinh);
}
