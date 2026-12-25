using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Entities;

public class NhanVien
{
    public required string MaNhanVien { get; set; }

    public required string HoTenNV { get; set; }

    public required VaiTro VaiTro { get; set; }

    public string? CuaSoLamViec { get; set; }

    public required string TrangThaiLamViec { get; set; }

    public required string TenDangNhap { get; set; }

    public required string MatKhauHash { get; set; }

    public int SoLanSaiMatKhau { get; set; }

    public DateTime? BiKhoaDen { get; set; }
}
