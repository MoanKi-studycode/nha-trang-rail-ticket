using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using NhaTrangRailTicket.IntegrationTests.Support;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Shifts;

public class ShiftServiceTests
{
    [SqlServerFact]
    public async Task Seller_has_at_most_one_open_shift()
    {
        await using var seats = await CreateAsync();
        Assert.Null(await seats.UseAsync((ShiftService service) => service.GetCurrentAsync()));
        await Assert.ThrowsAsync<ValidationException>(() => OpenAsync(seats, " "));

        var results = await ExchangeScenario.RunTogetherAsync(() => OpenAsync(seats), () => OpenAsync(seats));

        Assert.Equal([null, BusinessError.ShiftAlreadyOpen], results.Order());
        var shift = (await seats.UseAsync((ShiftService service) => service.GetCurrentAsync()))!;
        Assert.Equal(("Ca chiều", new DateOnly(2026, 1, 1), TrangThaiChotCa.DangMo), (shift.TenCa, shift.NgayTruc, shift.TrangThaiChotCa));
        Assert.Equal((null, null, seats.Clock.UtcNow), (shift.TenNhanVienKeToan, shift.GioKetThuc, shift.GioBatDau));
    }

    [SqlServerFact]
    public async Task Closing_stores_totals_and_cash_handover_is_collected_minus_refunded()
    {
        await using var seats = await CreateAsync();
        var shiftId = await OpenAsync(seats);
        var returnedTicket = await seats.SellTicketAsync(1);
        await seats.SellTicketAsync(2);
        await seats.SellTicketAsync(3, PhuongThucTT.POS, StudentFare);
        var transferTickets = await seats.HoldAndIssueAsync((4, FullFare));
        var transfer = await seats.RequestTransferAsync(transferTickets);
        await seats.PayAsync(transferTickets, PhuongThucTT.ChuyenKhoanQR, transfer.MaThamChieuNH);
        await MarkAsDamagedAsync(seats, SeatId(2));
        var record = await seats.SubmitAsync(returnedTicket, rate: 10);
        await seats.ApproveAsync(record.MaBienBan);
        seats.Clock.Advance(TimeSpan.FromHours(8));

        await ReconcileAllAsync(seats, shiftId);
        var report = await CloseAsync(seats, shiftId);

        Assert.Equal(new ShiftTotals(500_000, 250_000, 225_000, 225_000, 1), report.Totals);
        Assert.Equal((975_000m, 275_000m), (report.Totals.TongThu, report.Totals.TienMatBanGiao));
        Assert.Equal(report.Totals.TongThu, report.Payments.Sum(payment => payment.SoTienThanhToan));
        await using var context = seats.CreateDbContext();
        var stored = await context.CaTruc.AsNoTracking().SingleAsync();
        Assert.Equal((500_000m, 250_000m, 1), (stored.TongTienMatThucThu, stored.TongTienChuyenKhoan, stored.SoLuongVeHong));
        Assert.Equal(
            (TrangThaiChotCa.DaChotBanGiao, SignedInEmployee.DemoAccountantId, seats.Clock.UtcNow),
            (stored.TrangThaiChotCa, stored.MaNV_KeToan, stored.GioKetThuc));
    }

    [SqlServerFact]
    public async Task Shift_closes_only_when_nothing_is_left_to_settle()
    {
        await using var seats = await CreateAsync();
        var shiftId = await OpenAsync(seats);
        var soldTicket = await seats.SellTicketAsync(1);
        var record = await seats.SubmitAsync(soldTicket);
        Assert.Equal(BusinessError.PendingExchangeReturnsRemain, await CatchBusinessErrorAsync(() => CloseAsync(seats, shiftId)));

        await seats.RejectAsync(record.MaBienBan);
        seats.Employee.SignInAsSeller();
        var heldTickets = await seats.HoldAndIssueAsync((2, FullFare));
        Assert.Equal(BusinessError.HeldTicketsRemain, await CatchBusinessErrorAsync(() => CloseAsync(seats, shiftId)));

        seats.Employee.SignInAsSeller();
        await seats.PayAsync(heldTickets);
        var firstPayment = (await seats.ReadPaymentsAsync())[0].MaGiaoDich;
        await ReconcileAsync(seats, shiftId, firstPayment);
        Assert.Equal(BusinessError.UnreconciledPaymentsRemain, await CatchBusinessErrorAsync(() => CloseAsync(seats, shiftId)));

        await ReconcileAllAsync(seats, shiftId);
        Assert.Equal(TrangThaiChotCa.DaChotBanGiao, (await CloseAsync(seats, shiftId)).TrangThaiChotCa);
    }

    [SqlServerFact]
    public async Task Closed_shift_accepts_no_new_or_changed_payment_and_next_shift_starts_clean()
    {
        await using var seats = await CreateAsync();
        var closedShiftId = await OpenAsync(seats);
        var soldTicket = await seats.SellTicketAsync(1);
        await seats.ApproveAsync((await seats.SubmitAsync(await SellAsSellerAsync(seats, 2))).MaBienBan);
        await ReconcileAllAsync(seats, closedShiftId);
        var closedReport = await CloseAsync(seats, closedShiftId);

        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => CloseAsync(seats, closedShiftId)));
        Assert.Equal(
            BusinessError.NoOpenShift,
            await CatchBusinessErrorAsync(() => ReconcileAsync(seats, closedShiftId, closedReport.Payments[0].MaGiaoDich)));
        seats.Employee.SignInAsSeller();
        var heldTickets = await seats.HoldAndIssueAsync((3, FullFare));
        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => seats.PayAsync(heldTickets)));
        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => seats.SubmitAsync(soldTicket)));

        var nextShiftId = await OpenAsync(seats);
        Assert.Equal(new ShiftTotals(0, 0, 0, 0, 0), (await GetReportAsync(seats, nextShiftId)).Totals);
        Assert.Equal([nextShiftId, closedShiftId], await ListShiftIdsAsync(seats));
        await seats.PayAsync(heldTickets);

        Assert.Equal(250_000m, (await GetReportAsync(seats, nextShiftId)).Totals.TienMat);
        var reopenedReport = await GetReportAsync(seats, closedShiftId);
        Assert.Equal(closedReport.Totals, reopenedReport.Totals);
        Assert.Equal(closedReport.Payments, reopenedReport.Payments);
    }

    [SqlServerFact]
    public async Task Return_request_and_closing_at_the_same_time_never_both_succeed()
    {
        await using var seats = await CreateAsync();
        var shiftId = await OpenAsync(seats);
        var soldTicket = await seats.SellTicketAsync(1);
        await ReconcileAllAsync(seats, shiftId);
        var accountant = new SignedInEmployee(VaiTro.KeToan) { EmployeeId = SignedInEmployee.DemoAccountantId };
        await using var accountantServices = seats.CreateServicesFor(accountant);
        seats.Employee.SignInAsSeller();

        var results = await ExchangeScenario.RunTogetherAsync(
            () => seats.SubmitAsync(soldTicket),
            () => accountantServices.GetRequiredService<ShiftService>().CloseAsync(shiftId));

        Assert.Single(results, error => error is null);
        Assert.True(results.Single(error => error is not null) is BusinessError.NoOpenShift or BusinessError.PendingExchangeReturnsRemain);
    }

    [SqlServerFact]
    public async Task Each_role_does_only_its_part()
    {
        await using var seats = await CreateAsync();
        var shiftId = await OpenAsync(seats);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => seats.UseAsync((ShiftService service) => service.CloseAsync(shiftId)));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => seats.UseAsync(async (ShiftService service) =>
        {
            await service.ReconcileAsync(shiftId, []);
            return true;
        }));

        seats.Employee.EmployeeId = "NV-KHAC";
        Assert.Equal(BusinessError.ShiftNotFound, await CatchBusinessErrorAsync(() => GetReportAsync(seats, shiftId)));
        Assert.Empty(await ListShiftIdsAsync(seats));

        seats.Employee.SignInAsAccountant();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => OpenAsync(seats));
        Assert.Equal(shiftId, (await GetReportAsync(seats, shiftId)).MaCaTruc);
        Assert.Equal([shiftId], await ListShiftIdsAsync(seats));
        Assert.Equal(BusinessError.PaymentNotInShift, await CatchBusinessErrorAsync(() => ReconcileAsync(seats, shiftId, "GD-KHONG-CO")));

        seats.Employee.SignInAsSupervisor();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GetReportAsync(seats, shiftId));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => ListShiftIdsAsync(seats));
    }

    private static Task<string> OpenAsync(SeatTestContext seats, string name = "Ca chiều") =>
        seats.UseAsync((ShiftService service) => service.OpenAsync(new OpenShiftRequest(name)));

    private static Task<ShiftReport> GetReportAsync(SeatTestContext seats, string shiftId) =>
        seats.UseAsync((ShiftService service) => service.GetReportAsync(shiftId));

    private static async Task<IEnumerable<string>> ListShiftIdsAsync(SeatTestContext seats) =>
        (await seats.UseAsync((ShiftService service) => service.GetRecentAsync())).Select(shift => shift.MaCaTruc);

    private static Task<ShiftReport> CloseAsync(SeatTestContext seats, string shiftId)
    {
        seats.Employee.SignInAsAccountant();
        return seats.UseAsync((ShiftService service) => service.CloseAsync(shiftId));
    }

    private static Task ReconcileAsync(SeatTestContext seats, string shiftId, params string[] paymentIds)
    {
        seats.Employee.SignInAsAccountant();
        return seats.UseAsync(async (ShiftService service) =>
        {
            await service.ReconcileAsync(shiftId, paymentIds);
            return true;
        });
    }

    private static async Task ReconcileAllAsync(SeatTestContext seats, string shiftId) =>
        await ReconcileAsync(seats, shiftId, [.. (await seats.ReadPaymentsAsync()).Select(payment => payment.MaGiaoDich)]);

    private static Task<string> SellAsSellerAsync(SeatTestContext seats, int seat)
    {
        seats.Employee.SignInAsSeller();
        return seats.SellTicketAsync(seat);
    }

    private static async Task MarkAsDamagedAsync(SeatTestContext seats, string seatId)
    {
        await using var context = seats.CreateDbContext();
        await context.VeTau
            .Where(ticket => ticket.MaCho == seatId)
            .ExecuteUpdateAsync(update => update.SetProperty(ticket => ticket.TrangThaiVe, TrangThaiVe.PhoiHong));
    }
}
