using System.Globalization;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Web.Formatting;

public static class AuditLogFormat
{
    private const string Missing = "–";

    public static string FieldName(string column) => column switch
    {
        nameof(BienBanDoiTra.MaBienBan) => "Mã biên bản",
        nameof(BienBanDoiTra.MaNhanVien) => "Nhân viên lập",
        nameof(BienBanDoiTra.MaVe) => "Vé cũ",
        nameof(BienBanDoiTra.MaVeMoi) => "Vé mới",
        nameof(BienBanDoiTra.LoaiYeuCau) => "Yêu cầu",
        nameof(BienBanDoiTra.ThoiGianYeuCau) => "Lập lúc",
        nameof(BienBanDoiTra.LyDo) => "Lý do",
        nameof(BienBanDoiTra.TyLeKhauTru) => "Tỷ lệ khấu trừ",
        nameof(BienBanDoiTra.SoTienKhauTru) => "Tiền khấu trừ",
        nameof(BienBanDoiTra.SoTienHoanTra) => "Tiền hoàn trả",
        nameof(BienBanDoiTra.TrangThaiPheDuyet) => "Phê duyệt",
        nameof(VeTau.TrangThaiVe) => "Trạng thái vé",
        nameof(GiaoDichThanhToan.PhuongThucTT) => "Cách thu tiền",
        nameof(GiaoDichThanhToan.MaThamChieuNH) => "Mã tham chiếu ngân hàng",
        "LyDoTuChoi" => "Lý do từ chối",
        _ => column
    };

    public static string FieldValue(string column, string? value) => value is null
        ? Missing
        : column switch
        {
            nameof(BienBanDoiTra.LoaiYeuCau) => VietnameseLabels.For(Enum.Parse<LoaiYeuCau>(value)),
            nameof(BienBanDoiTra.TrangThaiPheDuyet) => VietnameseLabels.For(Enum.Parse<TrangThaiPheDuyet>(value)),
            nameof(VeTau.TrangThaiVe) => VietnameseLabels.For(Enum.Parse<TrangThaiVe>(value)),
            nameof(GiaoDichThanhToan.PhuongThucTT) => VietnameseLabels.For(Enum.Parse<PhuongThucTT>(value)),
            nameof(BienBanDoiTra.ThoiGianYeuCau) => VietnameseFormat.LocalTime(DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)),
            nameof(BienBanDoiTra.TyLeKhauTru) => VietnameseFormat.Percent(ParseNumber(value)),
            nameof(BienBanDoiTra.SoTienKhauTru) or nameof(BienBanDoiTra.SoTienHoanTra) => VietnameseFormat.Money(ParseNumber(value)),
            _ => value
        };

    private static decimal ParseNumber(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
