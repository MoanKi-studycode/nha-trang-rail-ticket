using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacCaTruc
{
    public static bool ChoPhepThayDoiGiaoDich(CaTruc caTruc) =>
        caTruc.TrangThaiChotCa == TrangThaiChotCa.DangMo;

    public static bool DangMoHopLe(CaTruc caTruc) =>
        caTruc.TrangThaiChotCa == TrangThaiChotCa.DangMo
        && caTruc.MaNV_KeToan is null
        && caTruc.GioKetThuc is null;
}
