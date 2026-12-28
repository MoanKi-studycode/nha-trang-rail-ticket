using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ExchangeReturnSummary(
    string MaBienBan,
    LoaiYeuCau LoaiYeuCau,
    decimal SoTienKhauTru,
    decimal SoTienHoanTra,
    decimal? ThanhTienVeMoi)
{
    public decimal? SoTienThuThem => ThanhTienVeMoi - SoTienHoanTra;
}
