using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacHanhKhach
{
    public const string GiayToCccd = "CCCD";
    public const string GiayToHoChieu = "Hộ chiếu";
    public const string GiayToNgaySinh = "Ngày sinh";

    public static bool LoaiGiayToHopLe(string loaiGiayTo) =>
        loaiGiayTo is GiayToCccd or GiayToHoChieu or GiayToNgaySinh;

    public static bool DaDinhDanh(HanhKhach hanhKhach) =>
        !string.IsNullOrWhiteSpace(hanhKhach.HoTen)
        && !string.IsNullOrWhiteSpace(hanhKhach.LoaiGiayTo)
        && !string.IsNullOrWhiteSpace(hanhKhach.SoGiayTo_NgaySinh);
}
