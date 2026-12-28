using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacChuyenTau
{
    public static bool DaKhoiHanh(ChuyenTau chuyenTau, DateTime gioVietNam) =>
        chuyenTau.NgayKhoiHanh.ToDateTime(chuyenTau.GioXuatPhat) <= gioVietNam;
}
