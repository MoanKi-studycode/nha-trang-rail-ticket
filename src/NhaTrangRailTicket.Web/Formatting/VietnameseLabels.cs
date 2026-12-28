using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Web.Formatting;

public static class VietnameseLabels
{
    public static string For(PhuongThucTT method) => method switch
    {
        PhuongThucTT.TienMat => "Tiền mặt",
        PhuongThucTT.ChuyenKhoanQR => "Chuyển khoản QR",
        PhuongThucTT.POS => "POS",
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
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
