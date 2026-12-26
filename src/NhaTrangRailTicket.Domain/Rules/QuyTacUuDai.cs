using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacUuDai
{
    public const string TrangThaiDangApDung = "Đang áp dụng";

    public static bool DangApDung(ChinhSachUuDai chinhSach) =>
        chinhSach.TrangThaiApDung == TrangThaiDangApDung;
}
