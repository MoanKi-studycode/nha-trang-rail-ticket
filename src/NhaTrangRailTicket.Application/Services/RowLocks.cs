using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Services;

internal static class RowLocks
{
    public static Task<CaTruc> LockShiftAsync(this IAppDbContext context, string shiftId, CancellationToken cancellationToken) =>
        context.CaTruc
            .FromSql($"SELECT * FROM CATRUC WITH (UPDLOCK, ROWLOCK) WHERE MaCaTruc = {shiftId}")
            .SingleAsync(cancellationToken);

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
