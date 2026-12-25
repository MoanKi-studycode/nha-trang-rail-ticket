namespace NhaTrangRailTicket.Domain.Entities;

public class ToaXe
{
    public required string MaToa { get; set; }

    public required string MaChuyenTau { get; set; }

    public required int SoToa { get; set; }

    public required string LoaiToa { get; set; }

    public required int SoLuongCho { get; set; }

    public ChuyenTau ChuyenTau { get; set; } = null!;

    public ICollection<ChoNgoi> DanhSachChoNgoi { get; } = [];
}
