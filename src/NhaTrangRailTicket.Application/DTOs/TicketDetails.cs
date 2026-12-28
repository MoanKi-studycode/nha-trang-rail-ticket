using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record TicketDetails(
    string MaVe,
    string MaDatCho,
    string HoTen,
    string TenDoiTuong,
    string MacTau,
    string GaDi,
    string GaDen,
    DateOnly NgayKhoiHanh,
    TimeOnly GioXuatPhat,
    int SoToa,
    int SoCho,
    decimal ThanhTien,
    TrangThaiVe TrangThaiVe,
    DateTime? GiuTamHetHan);
