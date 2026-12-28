using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Seats;
using NhaTrangRailTicket.IntegrationTests.Support;

namespace NhaTrangRailTicket.IntegrationTests.Sales;

internal static class SalesScenario
{
    public const string FullFare = "CS-TOANVE";
    public const string StudentFare = "CS-SINHVIEN";
    public const string ChildFare = "CS-TREEM";
    public const string ShiftId = "CA-MAU";

    public static async Task<TResult> UseAsync<TService, TResult>(this SeatTestContext seats, Func<TService, Task<TResult>> action)
        where TService : notnull
    {
        await using var scope = seats.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<TService>());
    }

    public static Task<IReadOnlyList<IssuedTicket>> IssueAsync(this SeatTestContext seats, params TicketRequest[] requests) =>
        seats.UseAsync((TicketIssuingService service) => service.IssueAsync(requests));

    public static Task<PaymentReceipt> PayAsync(
        this SeatTestContext seats,
        IEnumerable<IssuedTicket> tickets,
        PhuongThucTT method = PhuongThucTT.TienMat,
        string? reference = null) =>
        seats.UseAsync((PaymentService service) => service.PayAsync(new PaymentRequest(TicketIds(tickets), method, reference)));

    public static Task<BankTransferRequest> RequestTransferAsync(this SeatTestContext seats, IEnumerable<IssuedTicket> tickets) =>
        seats.UseAsync((PaymentService service) => service.CreateTransferRequestAsync(TicketIds(tickets)));

    public static async Task<IReadOnlyList<IssuedTicket>> HoldAndIssueAsync(this SeatTestContext seats, params (int Seat, string Policy)[] choices)
    {
        var hold = await seats.HoldAsync([.. choices.Select(choice => SeatTestContext.SeatId(choice.Seat))]);
        Assert.True(hold.Succeeded);
        var policyBySeat = choices.ToDictionary(choice => SeatTestContext.SeatId(choice.Seat), choice => choice.Policy);

        return await seats.IssueAsync([.. hold.HeldSeats.Select(seat => CreateRequest(seat, policyBySeat[seat.MaCho]))]);
    }

    public static TicketRequest CreateRequest(HeldSeat seat, string policyId = FullFare) =>
        new(seat.MaCho, seat.RowVersion, new PassengerInput("Khách Mẫu", "CCCD", "000000000000"), policyId);

    public static async Task OpenShiftAsync(this SeatTestContext seats, string employeeId = SignedInEmployee.DemoSellerId)
    {
        await using var context = seats.CreateDbContext();
        context.Add(new CaTruc
        {
            MaCaTruc = ShiftId,
            MaNV_BanVe = employeeId,
            NgayTruc = DateOnly.FromDateTime(seats.Clock.UtcNow),
            TenCa = "Ca mẫu",
            GioBatDau = seats.Clock.UtcNow,
            TrangThaiChotCa = TrangThaiChotCa.DangMo
        });
        await context.SaveChangesAsync();
    }

    public static async Task ScheduleDepartureAsync(this SeatTestContext seats, DateTime vietnamTime, string tripId = "SE2")
    {
        await using var context = seats.CreateDbContext();
        await context.ChuyenTau
            .Where(trip => trip.MaChuyenTau == tripId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(trip => trip.NgayKhoiHanh, DateOnly.FromDateTime(vietnamTime))
                .SetProperty(trip => trip.GioXuatPhat, TimeOnly.FromDateTime(vietnamTime)));
    }

    public static async Task<BusinessError> CatchBusinessErrorAsync(Func<Task> action) =>
        (await Assert.ThrowsAsync<BusinessRuleException>(action)).Error;

    private static string[] TicketIds(IEnumerable<IssuedTicket> tickets) => [.. tickets.Select(ticket => ticket.MaVe)];
}
