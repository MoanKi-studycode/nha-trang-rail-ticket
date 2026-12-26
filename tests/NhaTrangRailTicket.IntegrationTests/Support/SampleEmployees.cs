using Microsoft.AspNetCore.Identity;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.IntegrationTests.Support;

public static class SampleEmployees
{
    public const string CorrectPassword = "mat-khau-mau";
    public const string WrongPassword = "mat-khau-sai";

    private static readonly string PasswordHash = new PasswordHasher<NhanVien>().HashPassword(null!, CorrectPassword);

    public static NhanVien Create(VaiTro role, string workingStatus = QuyTacNhanVien.TrangThaiDangLamViec) => new()
    {
        MaNhanVien = $"NV-{role}",
        HoTenNV = $"Nhân viên mẫu {role}",
        VaiTro = role,
        TrangThaiLamViec = workingStatus,
        TenDangNhap = role.ToString(),
        MatKhauHash = PasswordHash
    };
}
