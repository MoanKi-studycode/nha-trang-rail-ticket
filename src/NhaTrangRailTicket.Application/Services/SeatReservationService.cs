using System.Data;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class SeatReservationService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    SeatStateNotifier notifier,
    TimeProvider timeProvider)
{
    public static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(10);
    private const int MaxAttempts = 3;

    public async Task<SeatHoldResult> HoldAsync(IReadOnlyCollection<string> seatIds, CancellationToken cancellationToken = default)
    {
        await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        var requestedIds = seatIds.Distinct().ToArray();
        if (requestedIds.Length == 0)
        {
            throw new ArgumentException("Phải chọn ít nhất một chỗ.", nameof(seatIds));
        }

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            if (await TryHoldAsync(requestedIds, cancellationToken) is { } result)
            {
                return result;
            }
        }

        return new SeatHoldResult([], requestedIds);
    }

    private async Task<SeatHoldResult?> TryHoldAsync(string[] requestedIds, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var now = timeProvider.GetUtcNowInSeconds();
        await context.EnsureSeatsCanBeSoldAsync(requestedIds, now, cancellationToken);
        var seats = await context.ChoNgoi.Where(seat => requestedIds.Contains(seat.MaCho)).ToListAsync(cancellationToken);
        var holdableSeats = seats.Where(seat => QuyTacChoNgoi.CoTheGiu(seat, now)).ToList();
        var unavailableIds = requestedIds.Except(holdableSeats.Select(seat => seat.MaCho)).ToArray();
        if (unavailableIds.Length > 0)
        {
            return new SeatHoldResult([], unavailableIds);
        }

        var expiredSeatIds = holdableSeats
            .Where(seat => QuyTacChoNgoi.DaHetHanGiu(seat, now))
            .Select(seat => seat.MaCho)
            .ToArray();
        MarkAsHeld(holdableSeats, now.Add(HoldDuration));

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }

        await context.CancelHeldTicketsAsync(expiredSeatIds, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        notifier.Publish(holdableSeats);

        return new SeatHoldResult(
            [.. holdableSeats.Select(seat => new HeldSeat(seat.MaCho, seat.GiuTamHetHan!.Value, seat.RowVersion))],
            []);
    }

    private static void MarkAsHeld(IEnumerable<ChoNgoi> seats, DateTime heldUntil)
    {
        foreach (var seat in seats)
        {
            seat.TrangThaiCho = TrangThaiCho.GiuTam;
            seat.GiuTamHetHan = heldUntil;
        }
    }
}
