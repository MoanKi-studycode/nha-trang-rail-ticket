using System.Data;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class ExpiredSeatReleaseService(IAppDbContextFactory contextFactory, SeatStateNotifier notifier, TimeProvider timeProvider)
{
    public async Task<int> ReleaseAllAsync(CancellationToken cancellationToken = default)
    {
        var releasedCount = 0;
        foreach (var seatId in await FindExpiredSeatIdsAsync(cancellationToken))
        {
            if (await TryReleaseAsync(seatId, cancellationToken))
            {
                releasedCount++;
            }
        }

        return releasedCount;
    }

    private async Task<List<string>> FindExpiredSeatIdsAsync(CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var now = timeProvider.GetUtcNowInSeconds();

        return await context.ChoNgoi
            .Where(seat => seat.TrangThaiCho == TrangThaiCho.GiuTam && seat.GiuTamHetHan <= now)
            .Select(seat => seat.MaCho)
            .ToListAsync(cancellationToken);
    }

    private async Task<bool> TryReleaseAsync(string seatId, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var seat = await context.ChoNgoi.SingleAsync(candidate => candidate.MaCho == seatId, cancellationToken);
        if (!QuyTacChoNgoi.DaHetHanGiu(seat, timeProvider.GetUtcNowInSeconds()))
        {
            return false;
        }

        seat.TrangThaiCho = TrangThaiCho.Trong;
        seat.GiuTamHetHan = null;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }

        await context.CancelHeldTicketsAsync([seatId], cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        notifier.Publish([seat]);

        return true;
    }
}
