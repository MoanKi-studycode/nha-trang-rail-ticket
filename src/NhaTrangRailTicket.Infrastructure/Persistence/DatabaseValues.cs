using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Infrastructure.Persistence;

internal static class DatabaseValues
{
    public static readonly IReadOnlyDictionary<TrangThaiCho, string> TrangThaiCho = new Dictionary<TrangThaiCho, string>
    {
        [Domain.Enums.TrangThaiCho.Trong] = "Trống",
        [Domain.Enums.TrangThaiCho.GiuTam] = "Giữ tạm",
        [Domain.Enums.TrangThaiCho.DaBan] = "Đã bán"
    };

    public static readonly IReadOnlyDictionary<VaiTro, string> VaiTro = new Dictionary<VaiTro, string>
    {
        [Domain.Enums.VaiTro.NhanVienBanVe] = "NV bán vé",
        [Domain.Enums.VaiTro.KeToan] = "Kế toán",
        [Domain.Enums.VaiTro.TrucBan] = "Trực ban"
    };

    public static readonly IReadOnlyDictionary<TrangThaiChotCa, string> TrangThaiChotCa = new Dictionary<TrangThaiChotCa, string>
    {
        [Domain.Enums.TrangThaiChotCa.DangMo] = "Đang mở",
        [Domain.Enums.TrangThaiChotCa.DaChotBanGiao] = "Đã chốt bàn giao"
    };

    public static readonly IReadOnlyDictionary<PhuongThucTT, string> PhuongThucTT = new Dictionary<PhuongThucTT, string>
    {
        [Domain.Enums.PhuongThucTT.TienMat] = "Tiền mặt",
        [Domain.Enums.PhuongThucTT.ChuyenKhoanQR] = "Chuyển khoản QR",
        [Domain.Enums.PhuongThucTT.POS] = "POS"
    };

    public static readonly IReadOnlyDictionary<TrangThaiDoiSoat, string> TrangThaiDoiSoat = new Dictionary<TrangThaiDoiSoat, string>
    {
        [Domain.Enums.TrangThaiDoiSoat.ChuaDoiSoat] = "Chưa đối soát",
        [Domain.Enums.TrangThaiDoiSoat.DaKhop] = "Đã khớp"
    };

    public static readonly IReadOnlyDictionary<TrangThaiVe, string> TrangThaiVe = new Dictionary<TrangThaiVe, string>
    {
        [Domain.Enums.TrangThaiVe.GiuTam] = "Giữ tạm",
        [Domain.Enums.TrangThaiVe.DaIn] = "Đã in",
        [Domain.Enums.TrangThaiVe.PhoiHong] = "Phôi hỏng",
        [Domain.Enums.TrangThaiVe.DaHuy] = "Đã hủy"
    };

    public static readonly IReadOnlyDictionary<LoaiYeuCau, string> LoaiYeuCau = new Dictionary<LoaiYeuCau, string>
    {
        [Domain.Enums.LoaiYeuCau.DoiVe] = "Đổi vé",
        [Domain.Enums.LoaiYeuCau.TraVe] = "Trả vé"
    };

    public static readonly IReadOnlyDictionary<TrangThaiPheDuyet, string> TrangThaiPheDuyet = new Dictionary<TrangThaiPheDuyet, string>
    {
        [Domain.Enums.TrangThaiPheDuyet.ChoDuyet] = "Chờ duyệt",
        [Domain.Enums.TrangThaiPheDuyet.DaHoanTien] = "Đã hoàn tiền",
        [Domain.Enums.TrangThaiPheDuyet.DaDoiVe] = "Đã đổi vé"
    };

    public static string InClause(string column, IEnumerable<string> values) =>
        $"{column} IN ({string.Join(", ", values.Select(value => $"N'{value}'"))})";
}
