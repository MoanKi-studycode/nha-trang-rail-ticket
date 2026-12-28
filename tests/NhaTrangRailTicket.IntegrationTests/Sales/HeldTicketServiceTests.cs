using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Sales;

public class HeldTicketServiceTests
{
    [SqlServerFact]
    public async Task Lists_only_own_unpaid_tickets_that_can_still_be_paid_here()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var soldTicket = await seats.SellTicketAsync(1);
        var booking = await seats.HoldAndIssueAsync((3, FullFare), (2, StudentFare));
        var exchangeTicket = await seats.IssueHeldTicketAsync(4);
        await seats.SubmitAsync(soldTicket, newTicketId: exchangeTicket);

        var heldTickets = await GetMineAsync(seats);

        Assert.Equal([(2, 225_000m, "Sinh viên"), (3, 250_000m, "Toàn vé")], heldTickets.Select(ticket => (ticket.SoCho, ticket.ThanhTien, ticket.TenDoiTuong)));
        Assert.All(heldTickets, ticket => Assert.Equal((booking[0].MaDatCho, "SE2", 1), (ticket.MaDatCho, ticket.MacTau, ticket.SoToa)));

        seats.Employee.EmployeeId = "NV-KHAC";
        Assert.Empty(await GetMineAsync(seats));

        seats.Employee.SignInAsSeller();
        seats.Clock.Advance(SeatReservationService.HoldDuration);
        Assert.Empty(await GetMineAsync(seats));

        seats.Employee.SignInAsSupervisor();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GetMineAsync(seats));
    }

    private static Task<IReadOnlyList<HeldTicket>> GetMineAsync(SeatTestContext seats) =>
        seats.UseAsync((HeldTicketService service) => service.GetMineAsync());
}
