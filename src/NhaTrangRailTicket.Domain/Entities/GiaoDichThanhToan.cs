using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Entities;

public class GiaoDichThanhToan
{
    public required string MaGiaoDich { get; set; }

    public required string MaCaTruc { get; set; }

    public required PhuongThucTT PhuongThucTT { get; set; }

    public required decimal SoTienThanhToan { get; set; }

    public string? MaThamChieuNH { get; set; }

    public required DateTime ThoiGianGiaoDich { get; set; }

    public required TrangThaiDoiSoat TrangThaiDoiSoat { get; set; }

    public CaTruc CaTruc { get; set; } = null!;

    public ICollection<VeTau> DanhSachVeTau { get; } = [];
}
