using FluentValidation;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using NhaTrangRailTicket.IntegrationTests.Support;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Exchanges;

public class TicketReturnTests
{
    [SqlServerFact]
    public async Task Approved_return_refunds_and_frees_the_seat_without_touching_payments()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var ticketId = await seats.SellTicketAsync(1);

        var summary = await seats.SubmitAsync(ticketId, rate: 10);

        Assert.Equal((LoaiYeuCau.TraVe, 25_000m, 225_000m, null), (summary.LoaiYeuCau, summary.SoTienKhauTru, summary.SoTienHoanTra, summary.SoTienThuThem));
        Assert.Equal(TrangThaiVe.DaIn, (await seats.ReadTicketAsync(ticketId)).TrangThaiVe);
        Assert.Equal(BusinessError.TicketNotExchangeable, await CatchBusinessErrorAsync(() => seats.SubmitAsync(ticketId)));

        var approval = await seats.ApproveAsync(summary.MaBienBan);

        Assert.Equal(225_000m, approval.SoTienHoanTra);
        Assert.Null(approval.NewTicketPayment);
        Assert.Equal(TrangThaiVe.DaHuy, (await seats.ReadTicketAsync(ticketId)).TrangThaiVe);
        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatId(1))).TrangThaiCho);
        Assert.Equal(TrangThaiPheDuyet.DaHoanTien, (await seats.FindRecordAsync(summary.MaBienBan))!.TrangThaiPheDuyet);
        Assert.Equal(250_000m, Assert.Single(await seats.ReadPaymentsAsync()).SoTienThanhToan);
        var entry = Assert.Single(await seats.ReadAuditLogAsync(summary.MaBienBan));
        Assert.Equal((AuditActions.Approved, SignedInEmployee.DemoSupervisorId), (entry.HanhDong, entry.MaNhanVien));

        seats.Employee.SignInAsSeller();
        Assert.Equal(BusinessError.TicketNotExchangeable, await CatchBusinessErrorAsync(() => seats.SubmitAsync(ticketId)));
        await seats.SellTicketAsync(1);
    }

    [SqlServerFact]
    public async Task Rejected_return_is_logged_and_can_be_submitted_again()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var ticketId = await seats.SellTicketAsync(1);
        var rejected = await seats.SubmitAsync(ticketId, rate: 20);

        await Assert.ThrowsAsync<ArgumentException>(() => seats.RejectAsync(rejected.MaBienBan, "  "));
        await seats.RejectAsync(rejected.MaBienBan, "Thiếu giấy tờ");

        Assert.Null(await seats.FindRecordAsync(rejected.MaBienBan));
        Assert.Equal(TrangThaiVe.DaIn, (await seats.ReadTicketAsync(ticketId)).TrangThaiVe);
        Assert.Equal(TrangThaiCho.DaBan, (await seats.ReadSeatAsync(SeatId(1))).TrangThaiCho);
        var entry = Assert.Single(await seats.ReadAuditLogAsync(rejected.MaBienBan));
        Assert.Equal((AuditActions.Rejected, SignedInEmployee.DemoSupervisorId), (entry.HanhDong, entry.MaNhanVien));
        Assert.Contains(ticketId, entry.DuLieuCu);
        Assert.Contains("Khách đổi kế hoạch", entry.DuLieuCu);
        Assert.Contains("Thiếu giấy tờ", entry.DuLieuMoi);

        seats.Employee.SignInAsSeller();
        var resubmitted = await seats.SubmitAsync(ticketId, rate: 10);
        await seats.ApproveAsync(resubmitted.MaBienBan);

        Assert.Equal(BusinessError.ExchangeReturnNotPending, await CatchBusinessErrorAsync(() => seats.RejectAsync(resubmitted.MaBienBan)));
        Assert.Equal(BusinessError.ExchangeReturnNotPending, await CatchBusinessErrorAsync(() => seats.ApproveAsync(resubmitted.MaBienBan)));
    }

    [SqlServerFact]
    public async Task Refund_needs_enough_cash_left_in_the_shift()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var firstRecord = await seats.SubmitAsync(await seats.SellTicketAsync(1, PhuongThucTT.POS), rate: 0);
        var secondRecord = await seats.SubmitAsync(await seats.SellTicketAsync(2, PhuongThucTT.POS), rate: 0);

        Assert.Equal(BusinessError.NotEnoughCash, await CatchBusinessErrorAsync(() => seats.ApproveAsync(firstRecord.MaBienBan)));
        Assert.Equal(TrangThaiPheDuyet.ChoDuyet, (await seats.FindRecordAsync(firstRecord.MaBienBan))!.TrangThaiPheDuyet);

        seats.Employee.SignInAsSeller();
        await seats.SellTicketAsync(3);
        await seats.ApproveAsync(firstRecord.MaBienBan);
        Assert.Equal(BusinessError.NotEnoughCash, await CatchBusinessErrorAsync(() => seats.ApproveAsync(secondRecord.MaBienBan)));
    }

    [SqlServerFact]
    public async Task Concurrent_actions_settle_each_record_once_and_never_overspend_cash()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var contestedTicket = await seats.SellTicketAsync(1);
        var submissions = await ExchangeScenario.RunTogetherAsync(
            () => seats.SubmitAsync(contestedTicket),
            () => seats.SubmitAsync(contestedTicket));
        Assert.Equal([null, BusinessError.TicketNotExchangeable], submissions.Order());

        var posRecord = await seats.SubmitAsync(await seats.SellTicketAsync(2, PhuongThucTT.POS), rate: 0);
        var otherPosRecord = await seats.SubmitAsync(await seats.SellTicketAsync(3, PhuongThucTT.POS), rate: 0);
        var approvals = await ExchangeScenario.RunTogetherAsync(
            () => seats.ApproveAsync(posRecord.MaBienBan),
            () => seats.ApproveAsync(otherPosRecord.MaBienBan));
        Assert.Equal([null, BusinessError.NotEnoughCash], approvals.Order());

        seats.Employee.SignInAsSeller();
        var lastRecord = await seats.SubmitAsync(await seats.SellTicketAsync(4), rate: 0);
        var decisions = await ExchangeScenario.RunTogetherAsync(
            () => seats.ApproveAsync(lastRecord.MaBienBan),
            () => seats.RejectAsync(lastRecord.MaBienBan));
        Assert.Equal([null, BusinessError.ExchangeReturnNotPending], decisions.Order());
        Assert.Single(await seats.ReadAuditLogAsync(lastRecord.MaBienBan));
    }

    [SqlServerFact]
    public async Task Submission_closes_at_vietnam_departure_time_but_earlier_requests_can_still_be_approved()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        await seats.ScheduleDepartureAsync(new DateOnly(2026, 1, 1), new TimeOnly(15, 5));
        var returnedInTime = await seats.SellTicketAsync(1);
        var tooLate = await seats.SellTicketAsync(2);
        var newTicket = await seats.IssueHeldTicketAsync(3);
        seats.Clock.Advance(TimeSpan.FromSeconds(299));
        var summary = await seats.SubmitAsync(returnedInTime);

        seats.Clock.Advance(TimeSpan.FromSeconds(1));

        Assert.Equal(BusinessError.TripAlreadyDeparted, await CatchBusinessErrorAsync(() => seats.SubmitAsync(tooLate)));
        Assert.Equal(BusinessError.TripAlreadyDeparted, await CatchBusinessErrorAsync(() => seats.SubmitAsync(tooLate, newTicketId: newTicket)));
        await seats.ApproveAsync(summary.MaBienBan);
        Assert.Equal(TrangThaiVe.DaHuy, (await seats.ReadTicketAsync(returnedInTime)).TrangThaiVe);
    }

    [SqlServerFact]
    public async Task Submission_requires_seller_open_shift_printed_ticket_and_valid_rate()
    {
        await using var seats = await CreateAsync();
        await seats.AddTicketAsync(SeatId(1), TrangThaiVe.DaIn);
        var ticketId = $"VE-{SeatId(1)}";
        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => seats.SubmitAsync(ticketId)));

        await seats.OpenShiftAsync();
        await Assert.ThrowsAsync<ValidationException>(() => seats.SubmitAsync(ticketId, rate: 100.01m));
        await Assert.ThrowsAsync<ValidationException>(() => seats.SubmitAsync(ticketId, rate: 1.234m));
        var heldTicket = await seats.IssueHeldTicketAsync(2);
        Assert.Equal(BusinessError.TicketNotExchangeable, await CatchBusinessErrorAsync(() => seats.SubmitAsync(heldTicket)));
        Assert.Equal(BusinessError.TicketNotExchangeable, await CatchBusinessErrorAsync(() => seats.SubmitAsync("VE-KHONG-CO")));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            seats.UseAsync((ExchangeReturnApprovalService service) => service.ApproveAsync("BB-MAU")));
        seats.Employee.SignInAsSupervisor();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => seats.SubmitAsync(ticketId));
    }
}
