using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Entities;

public class CaTruc
{
    public required string MaCaTruc { get; set; }

    public required string MaNV_BanVe { get; set; }

    public string? MaNV_KeToan { get; set; }

    public required DateOnly NgayTruc { get; set; }

    public required string TenCa { get; set; }

    public required DateTime GioBatDau { get; set; }

    public DateTime? GioKetThuc { get; set; }

    public decimal TongTienMatThucThu { get; set; }

    public decimal TongTienChuyenKhoan { get; set; }

    public int SoLuongVeHong { get; set; }

    public required TrangThaiChotCa TrangThaiChotCa { get; set; }

    public NhanVien NhanVienBanVe { get; set; } = null!;

    public NhanVien? NhanVienKeToan { get; set; }

    public ICollection<GiaoDichThanhToan> DanhSachGiaoDich { get; } = [];
}
