using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

internal static class SeatChanges
{
    public static void EnsureStillHeld(this ChoNgoi seat, DateTime now)
    {
        if (!QuyTacChoNgoi.DangDuocGiu(seat, now))
        {
            throw new BusinessRuleException(BusinessError.SeatHoldLost, $"Chỗ {seat.MaCho} đã hết hạn giữ, hãy giữ chỗ lại.");
        }
    }

    public static void Free(this ChoNgoi seat)
    {
        seat.TrangThaiCho = TrangThaiCho.Trong;
        seat.GiuTamHetHan = null;
    }
}
