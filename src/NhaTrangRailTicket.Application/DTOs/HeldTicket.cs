namespace NhaTrangRailTicket.Application.DTOs;

public sealed record HeldTicket(
    string MaVe,
    string MaDatCho,
    string HoTen,
    string MacTau,
    string GaDi,
    string GaDen,
    DateOnly NgayKhoiHanh,
    TimeOnly GioXuatPhat,
    int SoToa,
    int SoCho,
    string TenDoiTuong,
    decimal ThanhTien,
    DateTime GiuTamHetHan);
