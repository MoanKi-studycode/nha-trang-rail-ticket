using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Sales;

public class DepartedTripSaleTests
{
    private static readonly DateTime Departure = new(2026, 1, 1, 15, 5, 0);
    private const string SeatOnLaterTrip = "SE4-01-01";

    [SqlServerFact]
    public async Task Every_sale_step_closes_at_vietnam_departure_time()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        await seats.ScheduleDepartureAsync(Departure);
        var unpaidTickets = await seats.HoldAndIssueAsync((1, FullFare));
        var lastMinuteTickets = await seats.HoldAndIssueAsync((2, FullFare));
        var heldSeat = (await seats.HoldAsync(SeatId(3))).HeldSeats[0];

        seats.Clock.Advance(TimeSpan.FromSeconds(299));
        await seats.PayAsync(lastMinuteTickets);
        seats.Clock.Advance(TimeSpan.FromSeconds(1));

        Func<Task>[] blockedSteps =
        [
            () => seats.HoldAsync(SeatId(4)),
            () => seats.HoldAsync(SeatOnLaterTrip, SeatId(4)),
            () => seats.IssueAsync(CreateRequest(heldSeat)),
            () => seats.RequestTransferAsync(unpaidTickets),
            () => seats.PayAsync(unpaidTickets)
        ];
        foreach (var step in blockedSteps)
        {
            Assert.Equal(BusinessError.TripAlreadyDeparted, await CatchBusinessErrorAsync(step));
        }

        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatId(4))).TrangThaiCho);
        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatOnLaterTrip)).TrangThaiCho);
        Assert.Equal(TrangThaiVe.GiuTam, await seats.ReadTicketStatusAsync(SeatId(1)));
        Assert.True((await seats.HoldAsync(SeatOnLaterTrip)).Succeeded);
    }
}
