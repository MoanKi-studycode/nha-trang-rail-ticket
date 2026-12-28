using System.Linq.Expressions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public static class TripQueries
{
    public static IQueryable<ChuyenTau> Matching(this IQueryable<ChuyenTau> trips, TripSearch search)
    {
        if (Normalize(search.GaDi) is { } departureStation)
        {
            trips = trips.Where(trip => trip.GaDi == departureStation);
        }

        if (Normalize(search.GaDen) is { } arrivalStation)
        {
            trips = trips.Where(trip => trip.GaDen == arrivalStation);
        }

        if (search.NgayKhoiHanh is { } departureDate)
        {
            trips = trips.Where(trip => trip.NgayKhoiHanh == departureDate);
        }

        if (Normalize(search.MacTau)?.ToUpperInvariant() is { } trainCode)
        {
            trips = trips.Where(trip => trip.MacTau.StartsWith(trainCode));
        }

        return trips
            .OrderBy(trip => trip.NgayKhoiHanh)
            .ThenBy(trip => trip.GioXuatPhat)
            .ThenBy(trip => trip.MaChuyenTau);
    }

    public static IQueryable<CarriageSummary> SummarizeCarriages(this IQueryable<ToaXe> carriages, string tripId, DateTime now) =>
        carriages
            .Where(carriage => carriage.MaChuyenTau == tripId)
            .OrderBy(carriage => carriage.SoToa)
            .Select(carriage => new CarriageSummary(
                carriage.MaToa,
                carriage.SoToa,
                carriage.LoaiToa,
                carriage.SoLuongCho,
                carriage.DanhSachChoNgoi.AsQueryable().Count(IsAvailable(now))));

    public static IQueryable<TripAvailability> CountAvailableByTrip(this IQueryable<ChoNgoi> seats, IQueryable<string> tripIds, DateTime now) =>
        seats
            .Where(IsAvailable(now))
            .Where(seat => tripIds.Contains(seat.ToaXe.MaChuyenTau))
            .GroupBy(seat => seat.ToaXe.MaChuyenTau)
            .Select(trip => new TripAvailability(trip.Key, trip.Count()));

    public static IReadOnlyList<SeatTier> GroupByTier(this IEnumerable<ChoNgoi> seats, DateTime now) =>
        [.. seats
            .GroupBy(seat => seat.ViTriTang)
            .OrderBy(tier => tier.Key, StringComparer.Ordinal)
            .Select(tier => new SeatTier(tier.Key, [.. tier.OrderBy(seat => seat.SoCho).Select(seat => ToDetail(seat, now))]))];

    private static Expression<Func<ChoNgoi, bool>> IsAvailable(DateTime now) =>
        seat => seat.TrangThaiCho == TrangThaiCho.Trong
            || (seat.TrangThaiCho == TrangThaiCho.GiuTam && seat.GiuTamHetHan <= now);

    private static SeatDetail ToDetail(ChoNgoi seat, DateTime now) =>
        QuyTacChoNgoi.CoTheGiu(seat, now)
            ? new SeatDetail(seat.MaCho, seat.SoCho, seat.DonGiaGoc, TrangThaiCho.Trong, null)
            : new SeatDetail(seat.MaCho, seat.SoCho, seat.DonGiaGoc, seat.TrangThaiCho, seat.GiuTamHetHan);

    private static string? Normalize(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
