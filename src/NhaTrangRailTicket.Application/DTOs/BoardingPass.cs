namespace NhaTrangRailTicket.Application.DTOs;

public sealed record BoardingPass(
    string MaVe,
    string MaDatCho,
    string? MaTraCuuHoaDon,
    string ChuoiQRCode,
    string HoTen,
    string LoaiGiayTo,
    string SoGiayTo_NgaySinh,
    string MacTau,
    string GaDi,
    string GaDen,
    DateOnly NgayKhoiHanh,
    TimeOnly GioXuatPhat,
    int SoToa,
    string LoaiToa,
    int SoCho,
    string ViTriTang,
    string TenDoiTuong,
    decimal GiaVeGoc,
    decimal TienGiamGia,
    decimal ThanhTien);
