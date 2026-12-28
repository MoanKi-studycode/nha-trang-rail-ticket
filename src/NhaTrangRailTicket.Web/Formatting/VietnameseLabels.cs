using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Web.Formatting;

public static class VietnameseLabels
{
    public static string For(TrangThaiCho status) => status switch
    {
        TrangThaiCho.Trong => "Trống",
        TrangThaiCho.GiuTam => "Giữ tạm",
        TrangThaiCho.DaBan => "Đã bán",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    public static string For(PhuongThucTT method) => method switch
    {
        PhuongThucTT.TienMat => "Tiền mặt",
        PhuongThucTT.ChuyenKhoanQR => "Chuyển khoản QR",
        PhuongThucTT.POS => "POS",
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
    };

    public static string For(LoaiYeuCau type) => type switch
    {
        LoaiYeuCau.DoiVe => "Đổi vé",
        LoaiYeuCau.TraVe => "Trả vé",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };

    public static string For(TrangThaiPheDuyet status) => status switch
    {
        TrangThaiPheDuyet.ChoDuyet => "Chờ duyệt",
        TrangThaiPheDuyet.DaHoanTien => "Đã hoàn tiền",
        TrangThaiPheDuyet.DaDoiVe => "Đã đổi vé",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    public static string For(TrangThaiVe status) => status switch
    {
        TrangThaiVe.GiuTam => "Giữ tạm",
        TrangThaiVe.DaIn => "Đã in",
        TrangThaiVe.PhoiHong => "Phôi hỏng",
        TrangThaiVe.DaHuy => "Đã hủy",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    public static string For(TrangThaiDoiSoat status) => status switch
    {
        TrangThaiDoiSoat.ChuaDoiSoat => "Chưa đối soát",
        TrangThaiDoiSoat.DaKhop => "Đã khớp",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    public static string For(TrangThaiChotCa status) => status switch
    {
        TrangThaiChotCa.DangMo => "Đang mở",
        TrangThaiChotCa.DaChotBanGiao => "Đã chốt bàn giao",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };
}
