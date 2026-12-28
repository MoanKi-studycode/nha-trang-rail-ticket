using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

internal static class RowLocks
{
    public static async Task<CaTruc> LockOpenShiftAsync(this IAppDbContext context, string sellerId, CancellationToken cancellationToken)
    {
        var shiftId = await context.CaTruc
            .Where(shift => shift.MaNV_BanVe == sellerId && shift.TrangThaiChotCa == TrangThaiChotCa.DangMo)
            .OrderByDescending(shift => shift.GioBatDau)
            .Select(shift => shift.MaCaTruc)
            .FirstOrDefaultAsync(cancellationToken);
        if (shiftId is not null)
        {
            var shift = await context.CaTruc
                .FromSql($"SELECT * FROM CATRUC WITH (UPDLOCK, ROWLOCK) WHERE MaCaTruc = {shiftId}")
                .SingleAsync(cancellationToken);
            if (QuyTacCaTruc.DangMoHopLe(shift))
            {
                return shift;
            }
        }

        throw new BusinessRuleException(BusinessError.NoOpenShift, "Nhân viên bán vé không có ca đang mở.");
    }

    public static async Task<Dictionary<string, ChoNgoi>> LockSeatsAsync(
        this IAppDbContext context,
        IEnumerable<string> seatIds,
        CancellationToken cancellationToken)
    {
        var lockedSeats = new Dictionary<string, ChoNgoi>();
        foreach (var seatId in seatIds.Order(StringComparer.Ordinal))
        {
            var seat = await context.ChoNgoi
                .FromSql($"SELECT * FROM CHONGOI WITH (UPDLOCK, ROWLOCK) WHERE MaCho = {seatId}")
                .SingleOrDefaultAsync(cancellationToken);
            if (seat is not null)
            {
                lockedSeats[seatId] = seat;
            }
        }

        return lockedSeats;
    }
}
