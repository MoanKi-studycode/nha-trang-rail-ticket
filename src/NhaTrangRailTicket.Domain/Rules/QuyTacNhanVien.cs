using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacNhanVien
{
    public const string TrangThaiDangLamViec = "Đang làm việc";

    public static bool DangLamViec(NhanVien nhanVien) =>
        nhanVien.TrangThaiLamViec == TrangThaiDangLamViec;

    public static bool DangBiKhoa(NhanVien nhanVien, DateTime thoiDiemUtc) =>
        nhanVien.BiKhoaDen > thoiDiemUtc;
}
