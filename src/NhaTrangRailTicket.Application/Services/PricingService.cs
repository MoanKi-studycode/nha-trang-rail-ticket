using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class PricingService(IAppDbContextFactory contextFactory, ICurrentEmployeeAccessor currentEmployee)
{
    public async Task<IReadOnlyList<DiscountPolicy>> GetActivePoliciesAsync(CancellationToken cancellationToken = default)
    {
        await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);

        return await context.ChinhSachUuDai
            .Where(policy => policy.TrangThaiApDung == QuyTacUuDai.TrangThaiDangApDung)
            .OrderBy(policy => policy.TyLeGiamGia)
            .Select(policy => new DiscountPolicy(policy.MaChinhSach, policy.TenDoiTuong, policy.TyLeGiamGia, policy.DieuKienApDung))
            .ToListAsync(cancellationToken);
    }

    public static TicketPrice Calculate(ChoNgoi seat, ChinhSachUuDai policy)
    {
        if (!QuyTacUuDai.DangApDung(policy))
        {
            throw new BusinessRuleException(BusinessError.DiscountPolicyNotActive, $"Ưu đãi {policy.TenDoiTuong} không còn áp dụng.");
        }

        return Calculate(seat.DonGiaGoc, policy.TyLeGiamGia);
    }

    public static TicketPrice Calculate(decimal basePrice, decimal discountRate)
    {
        var discount = QuyTacVeTau.TinhTienGiamGia(basePrice, discountRate);

        return new TicketPrice(basePrice, discount, QuyTacVeTau.TinhThanhTien(basePrice, discount));
    }
}
