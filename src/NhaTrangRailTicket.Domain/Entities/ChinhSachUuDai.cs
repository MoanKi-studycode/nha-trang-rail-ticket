namespace NhaTrangRailTicket.Domain.Entities;

public class ChinhSachUuDai
{
    public required string MaChinhSach { get; set; }

    public required string TenDoiTuong { get; set; }

    public required decimal TyLeGiamGia { get; set; }

    public string? DieuKienApDung { get; set; }

    public required string TrangThaiApDung { get; set; }
}
