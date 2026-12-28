using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ExchangeReturnRecord(
    string MaBienBan,
    LoaiYeuCau LoaiYeuCau,
    TrangThaiPheDuyet TrangThaiPheDuyet,
    string TenNhanVien,
    DateTime ThoiGianYeuCau,
    string? LyDo,
    decimal TyLeKhauTru,
    decimal SoTienKhauTru,
    decimal SoTienHoanTra,
    TicketDetails VeCu,
    TicketDetails? VeMoi,
    PhuongThucTT? CachThuTienVeMoi,
    bool VeMoiConHan)
{
    public decimal? SoTienThuThem => VeMoi?.ThanhTien - SoTienHoanTra;
}
