using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Services;

internal sealed record LockedTickets(IReadOnlyDictionary<string, VeTau> Tickets, IReadOnlyDictionary<string, ChoNgoi> Seats)
{
    public VeTau? Find(string? ticketId) => ticketId is null ? null : Tickets.GetValueOrDefault(ticketId);

    public ChoNgoi SeatOf(VeTau ticket) => Seats[ticket.MaCho];

    public static async Task<LockedTickets> LoadAsync(
        IAppDbContext context,
        IEnumerable<string?> ticketIds,
        CancellationToken cancellationToken)
    {
        var requestedIds = ticketIds.OfType<string>().Distinct().ToArray();
        var seatIds = await context.VeTau
            .Where(ticket => requestedIds.Contains(ticket.MaVe))
            .Select(ticket => ticket.MaCho)
            .Distinct()
            .ToListAsync(cancellationToken);
        var seats = await context.LockSeatsAsync(seatIds, cancellationToken);
        var tickets = await context.VeTau
            .Where(ticket => requestedIds.Contains(ticket.MaVe))
            .ToDictionaryAsync(ticket => ticket.MaVe, cancellationToken);

        return new LockedTickets(tickets, seats);
    }
}
