using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

internal static class HeldTicketCancellation
{
    public static async Task CancelHeldTicketsAsync(
        this IAppDbContext context,
        IReadOnlyCollection<string> seatIds,
        CancellationToken cancellationToken)
    {
        if (seatIds.Count == 0)
        {
            return;
        }

        var heldTickets = await context.VeTau
            .Where(ticket => seatIds.Contains(ticket.MaCho) && ticket.TrangThaiVe == TrangThaiVe.GiuTam)
            .ToListAsync(cancellationToken);
        foreach (var ticket in heldTickets)
        {
            ticket.TrangThaiVe = TrangThaiVe.DaHuy;
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
