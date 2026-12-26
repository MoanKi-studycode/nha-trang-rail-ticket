namespace NhaTrangRailTicket.Application.DTOs;

public sealed record PassengerInput(string HoTen, string LoaiGiayTo, string SoGiayTo_NgaySinh, string? SoDienThoai = null);
