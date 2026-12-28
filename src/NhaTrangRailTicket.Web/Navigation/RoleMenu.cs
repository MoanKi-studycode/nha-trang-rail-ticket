using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Web.Navigation;

public static class RoleMenu
{
    private static readonly MenuItem[] Items =
    [
        new("/trips", "Đặt vé", "Tìm chuyến, chọn toa và xem chỗ còn trống.", VaiTro.NhanVienBanVe, VaiTro.TrucBan),
        new("/exchanges", "Đổi / trả vé", "Lập và theo dõi biên bản đổi, trả vé.", VaiTro.NhanVienBanVe, VaiTro.TrucBan),
        new("/damaged-tickets", "Phôi hỏng", "Ghi nhận phôi vé hỏng và cấp vé thay thế.", VaiTro.TrucBan),
        new("/audit-log", "Nhật ký", "Xem ai đã duyệt, từ chối, thu tiền đổi vé và ghi phôi hỏng.", VaiTro.TrucBan),
        new("/shifts", "Ca trực", "Xem doanh thu, đối soát và chốt ca.", VaiTro.NhanVienBanVe, VaiTro.KeToan)
    ];

    public static IReadOnlyList<MenuItem> For(VaiTro role) => [.. Items.Where(item => item.AllowedRoles.Contains(role))];

    public static string DisplayName(VaiTro role) => role switch
    {
        VaiTro.NhanVienBanVe => "Nhân viên bán vé",
        VaiTro.KeToan => "Kế toán",
        VaiTro.TrucBan => "Trực ban",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };
}
