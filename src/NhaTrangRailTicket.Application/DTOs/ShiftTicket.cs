using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ShiftTicket(
    string MaVe,
    string HoTen,
    string MacTau,
    DateOnly NgayKhoiHanh,
    TimeOnly GioXuatPhat,
    int SoToa,
    int SoCho,
    decimal ThanhTien,
    PhuongThucTT PhuongThucTT,
    DateTime ThoiGianGiaoDich,
    TrangThaiVe TrangThaiVe);
