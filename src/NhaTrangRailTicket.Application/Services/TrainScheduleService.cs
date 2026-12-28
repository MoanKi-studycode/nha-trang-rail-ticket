using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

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

        return await context.ChuyenTau
            .Matching(search)
            .Select(trip => new TripSummary(
                trip.MaChuyenTau,
                trip.MacTau,
                trip.GaDi,
                trip.GaDen,
                trip.NgayKhoiHanh,
                trip.GioXuatPhat,
                trip.TrangThaiChuyen))
            .ToListAsync(cancellationToken);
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
