using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Entities;

public class VeTau
{
    public required string MaVe { get; set; }

    public required string MaChinhSach { get; set; }

    public required string MaCho { get; set; }

    public required string MaChuyenTau { get; set; }

    public required string MaHanhKhach { get; set; }

    public string? MaGiaoDich { get; set; }

    public required string MaNhanVien { get; set; }

    public required string MaDatCho { get; set; }

    public string? MaTraCuuHoaDon { get; set; }

    public required string ChuoiQRCode { get; set; }

    public required decimal GiaVeGoc { get; init; }

    public required decimal TienGiamGia { get; init; }

    public required decimal ThanhTien { get; init; }

    public required DateTime NgayGioLap { get; set; }

    public required TrangThaiVe TrangThaiVe { get; set; }

    public ChinhSachUuDai ChinhSachUuDai { get; set; } = null!;

    public ChoNgoi ChoNgoi { get; set; } = null!;

    public ChuyenTau ChuyenTau { get; set; } = null!;

    public HanhKhach HanhKhach { get; set; } = null!;

    public GiaoDichThanhToan? GiaoDichThanhToan { get; set; }

    public NhanVien NhanVien { get; set; } = null!;
}
