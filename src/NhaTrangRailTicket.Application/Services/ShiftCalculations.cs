using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

internal static class ShiftCalculations
{
    public static async Task<ShiftTotals> CalculateTotalsAsync(this IAppDbContext context, CaTruc shift, CancellationToken cancellationToken)
    {
        var collectedByMethod = await context.GiaoDichThanhToan
            .Where(payment => payment.MaCaTruc == shift.MaCaTruc)
            .GroupBy(payment => payment.PhuongThucTT)
            .Select(group => new { Method = group.Key, Amount = group.Sum(payment => payment.SoTienThanhToan) })
            .ToDictionaryAsync(group => group.Method, group => group.Amount, cancellationToken);
        var refunded = await context.ExchangeReturnsOf(shift)
            .Where(record => record.TrangThaiPheDuyet != TrangThaiPheDuyet.ChoDuyet)
            .SumAsync(record => record.SoTienHoanTra, cancellationToken);
        var damagedTicketCount = await context.VeTau.CountAsync(
            ticket => ticket.GiaoDichThanhToan!.MaCaTruc == shift.MaCaTruc && ticket.TrangThaiVe == TrangThaiVe.PhoiHong,
            cancellationToken);

        return new ShiftTotals(
            collectedByMethod.GetValueOrDefault(PhuongThucTT.TienMat),
            collectedByMethod.GetValueOrDefault(PhuongThucTT.ChuyenKhoanQR),
            collectedByMethod.GetValueOrDefault(PhuongThucTT.POS),
            refunded,
            damagedTicketCount);
    }

    public static IQueryable<BienBanDoiTra> ExchangeReturnsOf(this IAppDbContext context, CaTruc shift) =>
        context.BienBanDoiTra.Where(record => record.MaNhanVien == shift.MaNV_BanVe
            && record.ThoiGianYeuCau >= shift.GioBatDau
            && (shift.GioKetThuc == null || record.ThoiGianYeuCau <= shift.GioKetThuc));
}
