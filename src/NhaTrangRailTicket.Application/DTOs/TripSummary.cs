namespace NhaTrangRailTicket.Application.DTOs;

public sealed record TripSummary(
    string MaChuyenTau,
    string MacTau,
    string GaDi,
    string GaDen,
    DateOnly NgayKhoiHanh,
    TimeOnly GioXuatPhat,
    string TrangThaiChuyen,
    bool DaKhoiHanh,
    int SoChoTrong);
