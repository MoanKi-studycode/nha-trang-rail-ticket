using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

internal static class PendingExchangeQueries
{
    public static Task<bool> AnyPendingExchangeAsync(
        this IAppDbContext context,
        IReadOnlyCollection<string> newTicketIds,
        CancellationToken cancellationToken) =>
        context.BienBanDoiTra.AnyAsync(
            record => record.MaVeMoi != null
                && newTicketIds.Contains(record.MaVeMoi)
                && record.TrangThaiPheDuyet == TrangThaiPheDuyet.ChoDuyet,
            cancellationToken);
}
