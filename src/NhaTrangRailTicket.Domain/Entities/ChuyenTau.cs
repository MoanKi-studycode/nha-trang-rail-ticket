namespace NhaTrangRailTicket.Domain.Entities;

public class ChuyenTau
{
    public required string MaChuyenTau { get; set; }

    public required string MacTau { get; set; }

    public required string GaDi { get; set; }

    public required string GaDen { get; set; }

    public required DateOnly NgayKhoiHanh { get; set; }

    public required TimeOnly GioXuatPhat { get; set; }

    public required string TrangThaiChuyen { get; set; }

    public ICollection<ToaXe> DanhSachToaXe { get; } = [];
}
