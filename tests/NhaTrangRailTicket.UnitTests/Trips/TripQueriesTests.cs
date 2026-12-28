using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.UnitTests.Trips;

public class TripQueriesTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly FirstDay = new(2026, 1, 2);

    private static readonly ChuyenTau[] Trips =
    [
        CreateTrip("SNT2-02", "SNT2", "Sài Gòn", "Nha Trang", FirstDay, 20),
        CreateTrip("SE4-03", "SE4", "Nha Trang", "Hà Nội", FirstDay.AddDays(1), 3),
        CreateTrip("SE2-02", "SE2", "Nha Trang", "Hà Nội", FirstDay, 5)
    ];

    [Fact]
    public void Empty_search_returns_all_trips_by_departure_time() =>
        AssertFound(new TripSearch(" ", "", null, null), "SE2-02", "SNT2-02", "SE4-03");

    [Fact]
    public void Each_criterion_narrows_the_result()
    {
        AssertFound(new TripSearch(GaDi: " Nha Trang "), "SE2-02", "SE4-03");
        AssertFound(new TripSearch(GaDen: "Nha Trang"), "SNT2-02");
        AssertFound(new TripSearch(NgayKhoiHanh: FirstDay), "SE2-02", "SNT2-02");
        AssertFound(new TripSearch(MacTau: "se"), "SE2-02", "SE4-03");
        AssertFound(new TripSearch(MacTau: "SNT2"), "SNT2-02");
        AssertFound(new TripSearch("Nha Trang", "Hà Nội", FirstDay, "SE"), "SE2-02");
        AssertFound(new TripSearch("Nha Trang", "Hà Nội", FirstDay.AddDays(5)));
    }

    [Fact]
    public void Carriages_are_ordered_and_expired_holds_count_as_available()
    {
        var firstCarriage = CreateCarriage("T1", 1,
            CreateSeat(1, "T1", TrangThaiCho.Trong),
            CreateSeat(2, "T1", TrangThaiCho.GiuTam, Now),
            CreateSeat(3, "T1", TrangThaiCho.GiuTam, Now.AddSeconds(1)),
            CreateSeat(4, "T1", TrangThaiCho.DaBan));
        var fullCarriage = CreateCarriage("T2", 2, CreateSeat(1, "T1", TrangThaiCho.DaBan));
        var emptyCarriage = CreateCarriage("T3", 3);
        var otherTrip = CreateCarriage("KHAC", 1);
        otherTrip.MaChuyenTau = "KHAC";

        var summaries = new[] { emptyCarriage, otherTrip, fullCarriage, firstCarriage }.AsQueryable().SummarizeCarriages("CT01", Now);

        Assert.Equal([("T1", 2), ("T2", 0), ("T3", 0)], summaries.Select(carriage => ValueTuple.Create(carriage.MaToa, carriage.SoChoTrong)));
    }

    [Fact]
    public void Seats_are_grouped_by_tier_and_expired_hold_is_shown_as_free()
    {
        var heldUntil = Now.AddMinutes(3);
        var tiers = new[]
        {
            CreateSeat(6, "T3", TrangThaiCho.DaBan),
            CreateSeat(4, "T1", TrangThaiCho.GiuTam, heldUntil),
            CreateSeat(2, "T2", TrangThaiCho.Trong),
            CreateSeat(1, "T1", TrangThaiCho.GiuTam, Now)
        }.GroupByTier(Now);

        Assert.Equal(["T1", "T2", "T3"], tiers.Select(tier => tier.ViTriTang));
        Assert.Equal(
            [new SeatDetail("CHO1", 1, 100_000, TrangThaiCho.Trong, null), new SeatDetail("CHO4", 4, 100_000, TrangThaiCho.GiuTam, heldUntil)],
            tiers[0].Seats);
    }

    private static void AssertFound(TripSearch search, params string[] expectedIds) =>
        Assert.Equal(expectedIds, Trips.AsQueryable().Matching(search).Select(trip => trip.MaChuyenTau));

    private static ChuyenTau CreateTrip(string id, string trainCode, string from, string to, DateOnly date, int hour) => new()
    {
        MaChuyenTau = id,
        MacTau = trainCode,
        GaDi = from,
        GaDen = to,
        NgayKhoiHanh = date,
        GioXuatPhat = new TimeOnly(hour, 0),
        TrangThaiChuyen = "Mẫu"
    };

    private static ToaXe CreateCarriage(string id, int number, params ChoNgoi[] seats)
    {
        var carriage = new ToaXe { MaToa = id, MaChuyenTau = "CT01", SoToa = number, LoaiToa = "Khoang 6", SoLuongCho = 6 };
        foreach (var seat in seats)
        {
            carriage.DanhSachChoNgoi.Add(seat);
        }

        return carriage;
    }

    private static ChoNgoi CreateSeat(int number, string tier, TrangThaiCho status, DateTime? heldUntil = null) => new()
    {
        MaCho = $"CHO{number}",
        MaToa = "T1",
        SoCho = number,
        ViTriTang = tier,
        DonGiaGoc = 100_000,
        TrangThaiCho = status,
        GiuTamHetHan = heldUntil
    };
}
