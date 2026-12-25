using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Entities;

public class BienBanDoiTra
{
    public required string MaBienBan { get; set; }

    public required string MaNhanVien { get; set; }

    public required string MaVe { get; set; }

    public string? MaVeMoi { get; set; }

    public required LoaiYeuCau LoaiYeuCau { get; set; }

    public required DateTime ThoiGianYeuCau { get; set; }

    public string? LyDo { get; set; }

    public required decimal TyLeKhauTru { get; set; }

    public required decimal SoTienKhauTru { get; set; }

    public required decimal SoTienHoanTra { get; set; }

    public required TrangThaiPheDuyet TrangThaiPheDuyet { get; set; }

    public NhanVien NhanVien { get; set; } = null!;

    public VeTau VeTau { get; set; } = null!;

    public VeTau? VeTauMoi { get; set; }
}
