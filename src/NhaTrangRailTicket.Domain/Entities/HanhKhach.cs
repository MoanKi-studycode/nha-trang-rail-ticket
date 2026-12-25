namespace NhaTrangRailTicket.Domain.Entities;

public class HanhKhach
{
    public required string MaHanhKhach { get; set; }

    public required string HoTen { get; set; }

    public required string LoaiGiayTo { get; set; }

    public required string SoGiayTo_NgaySinh { get; set; }

    public string? SoDienThoai { get; set; }
}
