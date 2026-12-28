using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

internal static class TripDepartureGuard
{
    private const string CannotSell = "Tàu đã khởi hành nên không giữ chỗ hoặc bán vé của chuyến này được nữa.";
    private const string CannotExchange = "Tàu đã khởi hành nên không đổi hoặc trả vé này được nữa.";

    public static Task EnsureSeatsCanBeSoldAsync(
        this IAppDbContext context,
        IReadOnlyCollection<string> seatIds,
        DateTime now,
        CancellationToken cancellationToken) =>
        EnsureNotDepartedAsync(
            context.ChoNgoi.Where(seat => seatIds.Contains(seat.MaCho)).Select(seat => seat.ToaXe.ChuyenTau),
            now,
            CannotSell,
            cancellationToken);

    public static Task EnsureTicketsCanBeSoldAsync(
        this IAppDbContext context,
        IEnumerable<VeTau> tickets,
        DateTime now,
        CancellationToken cancellationToken) =>
        EnsureNotDepartedAsync(FindTrips(context, tickets), now, CannotSell, cancellationToken);

    public static Task EnsureTicketCanBeExchangedAsync(
        this IAppDbContext context,
        VeTau ticket,
        DateTime now,
        CancellationToken cancellationToken) =>
        EnsureNotDepartedAsync(FindTrips(context, [ticket]), now, CannotExchange, cancellationToken);

    private static IQueryable<ChuyenTau> FindTrips(IAppDbContext context, IEnumerable<VeTau> tickets)
    {
        var tripIds = tickets.Select(ticket => ticket.MaChuyenTau).Distinct().ToArray();

        return context.ChuyenTau.Where(trip => tripIds.Contains(trip.MaChuyenTau));
    }

    private static async Task EnsureNotDepartedAsync(
        IQueryable<ChuyenTau> trips,
        DateTime now,
        string message,
        CancellationToken cancellationToken)
    {
        var vietnamTime = TimeProviderExtensions.ToVietnamTime(now);
        var relatedTrips = await trips.AsNoTracking().Distinct().ToListAsync(cancellationToken);
        if (relatedTrips.Any(trip => QuyTacChuyenTau.DaKhoiHanh(trip, vietnamTime)))
        {
            throw new BusinessRuleException(BusinessError.TripAlreadyDeparted, message);
        }
    }
}
