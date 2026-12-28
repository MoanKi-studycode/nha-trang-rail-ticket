using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacChuyenTau
{
    public static bool DaKhoiHanh(ChuyenTau chuyenTau, DateTime gioVietNam) =>
        DaKhoiHanh(chuyenTau.NgayKhoiHanh, chuyenTau.GioXuatPhat, gioVietNam);

    public static bool DaKhoiHanh(DateOnly ngayKhoiHanh, TimeOnly gioXuatPhat, DateTime gioVietNam) =>
        ngayKhoiHanh.ToDateTime(gioXuatPhat) <= gioVietNam;
}
