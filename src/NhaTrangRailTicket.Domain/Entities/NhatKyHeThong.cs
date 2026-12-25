namespace NhaTrangRailTicket.Domain.Entities;

public class NhatKyHeThong
{
    public long Id { get; set; }

    public string? MaNhanVien { get; set; }

    public DateTime ThoiGian { get; set; }

    public required string HanhDong { get; set; }

    public required string TenBang { get; set; }

    public required string KhoaBanGhi { get; set; }

    public string? DuLieuCu { get; set; }

    public string? DuLieuMoi { get; set; }

    public NhanVien? NhanVien { get; set; }
}
