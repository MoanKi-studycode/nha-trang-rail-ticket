using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class TrainScheduleService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<TripSummary>> SearchTripsAsync(TripSearch search, CancellationToken cancellationToken = default)
    {
        await RequireScheduleReaderAsync();
        await using var context = await contextFactory.CreateAsync(cancellationToken);

        var now = timeProvider.GetUtcNowInSeconds();
        var vietnamTime = TimeProviderExtensions.ToVietnamTime(now);
        var matchingTrips = context.ChuyenTau.AsNoTracking().Matching(search);
        if (search.AnChuyenDaChay)
        {
            var today = DateOnly.FromDateTime(vietnamTime);
            matchingTrips = matchingTrips.Where(trip => trip.NgayKhoiHanh >= today);
        }

        var trips = await matchingTrips.ToListAsync(cancellationToken);
        var availableSeats = await context.ChoNgoi
            .CountAvailableByTrip(matchingTrips.Select(trip => trip.MaChuyenTau), now)
            .ToDictionaryAsync(trip => trip.MaChuyenTau, trip => trip.SoChoTrong, cancellationToken);

        return [.. trips
            .Select(trip => new TripSummary(
                trip.MaChuyenTau,
                trip.MacTau,
                trip.GaDi,
                trip.GaDen,
                trip.NgayKhoiHanh,
                trip.GioXuatPhat,
                trip.TrangThaiChuyen,
                QuyTacChuyenTau.DaKhoiHanh(trip, vietnamTime),
                availableSeats.GetValueOrDefault(trip.MaChuyenTau)))
            .Where(trip => !search.AnChuyenDaChay || !trip.DaKhoiHanh)];
    }

    public async Task<TripStations> GetStationsAsync(CancellationToken cancellationToken = default)
    {
        await RequireScheduleReaderAsync();
        await using var context = await contextFactory.CreateAsync(cancellationToken);

        return new TripStations(
            await context.ChuyenTau.Select(trip => trip.GaDi).Distinct().Order().ToListAsync(cancellationToken),
            await context.ChuyenTau.Select(trip => trip.GaDen).Distinct().Order().ToListAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<CarriageSummary>> GetCarriagesAsync(string tripId, CancellationToken cancellationToken = default)
    {
        await RequireScheduleReaderAsync();
        await using var context = await contextFactory.CreateAsync(cancellationToken);

        return await context.ToaXe
            .SummarizeCarriages(tripId, timeProvider.GetUtcNowInSeconds())
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SeatTier>> GetSeatMapAsync(string carriageId, CancellationToken cancellationToken = default)
    {
        await RequireScheduleReaderAsync();
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var seats = await context.ChoNgoi
            .AsNoTracking()
            .Where(seat => seat.MaToa == carriageId)
            .ToListAsync(cancellationToken);

        return seats.GroupByTier(timeProvider.GetUtcNowInSeconds());
    }

    private Task RequireScheduleReaderAsync() =>
        currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe, VaiTro.TrucBan);
}
