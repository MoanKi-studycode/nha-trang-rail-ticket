using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;

namespace NhaTrangRailTicket.IntegrationTests.Shifts;

public class ShiftTicketServiceTests
{
    [SqlServerFact]
    public async Task Seller_sees_only_paid_tickets_of_their_own_shift()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        var group = await seats.HoldAndIssueAsync((2, StudentFare), (1, FullFare));
        await seats.PayAsync(group, PhuongThucTT.POS);
        seats.Clock.Advance(TimeSpan.FromMinutes(1));
        var single = await seats.HoldAndIssueAsync((3, FullFare));
        await seats.PayAsync(single);
        await seats.HoldAndIssueAsync((4, FullFare));

        var tickets = await GetAsync(seats);

        Assert.Equal(
            [(3, 250_000m, PhuongThucTT.TienMat), (1, 250_000m, PhuongThucTT.POS), (2, 225_000m, PhuongThucTT.POS)],
            tickets.Select(ticket => (ticket.SoCho, ticket.ThanhTien, ticket.PhuongThucTT)));
        Assert.All(tickets, ticket => Assert.Equal(("Khách Mẫu", "SE2", 1, TrangThaiVe.DaIn), (ticket.HoTen, ticket.MacTau, ticket.SoToa, ticket.TrangThaiVe)));

        seats.Employee.EmployeeId = "NV-KHAC";
        Assert.Empty(await GetAsync(seats));
        await using var accountant = await SeatTestContext.CreateAsync(VaiTro.KeToan);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GetAsync(accountant));
    }

    private static Task<IReadOnlyList<ShiftTicket>> GetAsync(SeatTestContext seats) =>
        seats.UseAsync((ShiftTicketService service) => service.GetMineAsync(ShiftId));
}
