using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record AuthenticatedEmployee(string MaNhanVien, string HoTenNV, VaiTro VaiTro);
