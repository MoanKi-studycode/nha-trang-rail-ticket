using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Entities;

public class ChoNgoi
{
    public required string MaCho { get; set; }

    public required string MaToa { get; set; }

    public required int SoCho { get; set; }

    public required string ViTriTang { get; set; }

    public required decimal DonGiaGoc { get; set; }

    public required TrangThaiCho TrangThaiCho { get; set; }

    public DateTime? GiuTamHetHan { get; set; }

    public byte[] RowVersion { get; set; } = [];

    public ToaXe ToaXe { get; set; } = null!;
}
