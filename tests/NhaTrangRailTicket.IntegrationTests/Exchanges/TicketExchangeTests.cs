using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Exchanges;

public class TicketExchangeTests
{
    [SqlServerFact]
    public async Task Approved_exchange_sells_new_ticket_at_full_price_and_cancels_old_one()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var oldTicket = await seats.SellTicketAsync(1);
        var newTicket = await seats.IssueHeldTicketAsync(2);

        var summary = await seats.SubmitAsync(oldTicket, rate: 10, newTicket);

        Assert.Equal((LoaiYeuCau.DoiVe, 225_000m, 250_000m, 25_000m), (summary.LoaiYeuCau, summary.SoTienHoanTra, summary.ThanhTienVeMoi, summary.SoTienThuThem));
        Assert.Equal(BusinessError.TicketNotPayable, await CatchBusinessErrorAsync(() => PayDirectlyAsync(seats, newTicket)));
        Assert.Equal(BusinessError.ExchangePaymentNotConfirmed, await CatchBusinessErrorAsync(() => seats.ApproveAsync(summary.MaBienBan)));

        seats.Employee.SignInAsSeller();
        await seats.ConfirmPaymentAsync(summary.MaBienBan);
        var approval = await seats.ApproveAsync(summary.MaBienBan);

        var payment = Assert.Single(await seats.ReadPaymentsAsync(), payment => payment.MaGiaoDich == approval.NewTicketPayment!.MaGiaoDich);
        Assert.Equal((ShiftId, PhuongThucTT.TienMat, 250_000m), (payment.MaCaTruc, payment.PhuongThucTT, payment.SoTienThanhToan));
        var soldTicket = await seats.ReadTicketAsync(newTicket);
        Assert.Equal((TrangThaiVe.DaIn, payment.MaGiaoDich), (soldTicket.TrangThaiVe, soldTicket.MaGiaoDich));
        Assert.NotNull(soldTicket.MaTraCuuHoaDon);
        Assert.Equal(TrangThaiVe.DaHuy, (await seats.ReadTicketAsync(oldTicket)).TrangThaiVe);
        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatId(1))).TrangThaiCho);
        var newSeat = await seats.ReadSeatAsync(SeatId(2));
        Assert.Equal((TrangThaiCho.DaBan, null), (newSeat.TrangThaiCho, newSeat.GiuTamHetHan));
        Assert.Equal(TrangThaiPheDuyet.DaDoiVe, (await seats.FindRecordAsync(summary.MaBienBan))!.TrangThaiPheDuyet);
        Assert.Equal(
            [AuditActions.PaymentConfirmed, AuditActions.Approved],
            (await seats.ReadAuditLogAsync(summary.MaBienBan)).Select(entry => entry.HanhDong));
    }

    [SqlServerFact]
    public async Task Qr_exchange_uses_the_latest_confirmation_and_its_reference()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var oldTicket = await seats.SellTicketAsync(1);
        var summary = await seats.SubmitAsync(oldTicket, rate: 0, await seats.IssueHeldTicketAsync(2, StudentFare));
        Assert.Equal(-25_000m, summary.SoTienThuThem);

        Assert.Equal(
            BusinessError.TransferRequestInvalid,
            await CatchBusinessErrorAsync(() => seats.ConfirmPaymentAsync(summary.MaBienBan, PhuongThucTT.ChuyenKhoanQR, "MOCK-SAI")));
        await seats.ConfirmPaymentAsync(summary.MaBienBan, PhuongThucTT.POS);
        var transfer = await seats.RequestExchangeTransferAsync(summary.MaBienBan);
        await seats.ConfirmPaymentAsync(summary.MaBienBan, PhuongThucTT.ChuyenKhoanQR, transfer.MaThamChieuNH);

        var payment = (await seats.ApproveAsync(summary.MaBienBan)).NewTicketPayment!;

        Assert.Equal((PhuongThucTT.ChuyenKhoanQR, transfer.MaThamChieuNH, 225_000m), (payment.PhuongThucTT, payment.MaThamChieuNH, payment.SoTienThanhToan));
    }

    [SqlServerFact]
    public async Task Rejected_exchange_cancels_new_ticket_and_keeps_old_one()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var oldTicket = await seats.SellTicketAsync(1);
        var newTicket = await seats.IssueHeldTicketAsync(2);
        var summary = await seats.SubmitAsync(oldTicket, newTicketId: newTicket);

        await seats.RejectAsync(summary.MaBienBan);

        Assert.Equal(TrangThaiVe.DaIn, (await seats.ReadTicketAsync(oldTicket)).TrangThaiVe);
        Assert.Equal(TrangThaiVe.DaHuy, (await seats.ReadTicketAsync(newTicket)).TrangThaiVe);
        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatId(2))).TrangThaiCho);
        seats.Employee.SignInAsSeller();
        await seats.SubmitAsync(oldTicket, newTicketId: await seats.IssueHeldTicketAsync(2));
    }

    [SqlServerFact]
    public async Task Expired_new_ticket_must_be_replaced_and_payment_confirmed_again()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var oldTicket = await seats.SellTicketAsync(1);
        var expiredTicket = await seats.IssueHeldTicketAsync(2);
        var summary = await seats.SubmitAsync(oldTicket, newTicketId: expiredTicket);
        await seats.ConfirmPaymentAsync(summary.MaBienBan);

        seats.Clock.Advance(SeatReservationService.HoldDuration);
        Assert.Equal(BusinessError.SeatHoldLost, await CatchBusinessErrorAsync(() => seats.ApproveAsync(summary.MaBienBan)));
        await seats.ReleaseExpiredAsync();
        Assert.Equal(BusinessError.SeatHoldLost, await CatchBusinessErrorAsync(() => seats.ApproveAsync(summary.MaBienBan)));

        seats.Employee.SignInAsSeller();
        var replacement = await seats.IssueHeldTicketAsync(3);
        await seats.ReplaceNewTicketAsync(summary.MaBienBan, replacement);
        Assert.Equal(BusinessError.ExchangePaymentNotConfirmed, await CatchBusinessErrorAsync(() => seats.ApproveAsync(summary.MaBienBan)));

        seats.Employee.SignInAsSeller();
        await seats.ConfirmPaymentAsync(summary.MaBienBan);
        await seats.ApproveAsync(summary.MaBienBan);
        Assert.Equal(TrangThaiVe.DaIn, (await seats.ReadTicketAsync(replacement)).TrangThaiVe);
        Assert.Equal(TrangThaiVe.DaHuy, (await seats.ReadTicketAsync(expiredTicket)).TrangThaiVe);
    }

    [SqlServerFact]
    public async Task Replacing_a_live_new_ticket_releases_its_seat()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var oldTicket = await seats.SellTicketAsync(1);
        var firstChoice = await seats.IssueHeldTicketAsync(2);
        var summary = await seats.SubmitAsync(oldTicket, newTicketId: firstChoice);

        await seats.ReplaceNewTicketAsync(summary.MaBienBan, await seats.IssueHeldTicketAsync(3));

        Assert.Equal(TrangThaiVe.DaHuy, (await seats.ReadTicketAsync(firstChoice)).TrangThaiVe);
        Assert.Equal(TrangThaiCho.Trong, (await seats.ReadSeatAsync(SeatId(2))).TrangThaiCho);
    }

    [SqlServerFact]
    public async Task Departed_new_trip_blocks_every_exchange_step_until_ticket_is_replaced()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        await seats.ScheduleDepartureAsync(new DateTime(2026, 1, 1, 15, 5, 0), "SE4");
        var oldTicket = await seats.SellTicketAsync(1);
        var otherOldTicket = await seats.SellTicketAsync(2);
        var departingTicket = await IssueOnAsync(seats, "SE4-01-01");
        var otherDepartingTicket = await IssueOnAsync(seats, "SE4-01-02");
        var summary = await seats.SubmitAsync(oldTicket, newTicketId: departingTicket);
        await seats.ConfirmPaymentAsync(summary.MaBienBan);

        seats.Clock.Advance(TimeSpan.FromMinutes(5));

        Func<Task>[] blockedSteps =
        [
            () => seats.SubmitAsync(otherOldTicket, newTicketId: otherDepartingTicket),
            () => seats.ReplaceNewTicketAsync(summary.MaBienBan, otherDepartingTicket),
            () => seats.RequestExchangeTransferAsync(summary.MaBienBan),
            () => seats.ConfirmPaymentAsync(summary.MaBienBan),
            () => seats.ApproveAsync(summary.MaBienBan)
        ];
        foreach (var step in blockedSteps)
        {
            Assert.Equal(BusinessError.TripAlreadyDeparted, await CatchBusinessErrorAsync(step));
        }

        seats.Employee.SignInAsSeller();
        await seats.ReplaceNewTicketAsync(summary.MaBienBan, await seats.IssueHeldTicketAsync(3));
        await seats.ConfirmPaymentAsync(summary.MaBienBan);
        await seats.ApproveAsync(summary.MaBienBan);
        Assert.Equal(TrangThaiVe.DaHuy, (await seats.ReadTicketAsync(departingTicket)).TrangThaiVe);
    }

    [SqlServerFact]
    public async Task Failed_approval_leaves_nothing_behind()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var oldTicket = await seats.SellTicketAsync(1, PhuongThucTT.POS);
        var newTicket = await seats.IssueHeldTicketAsync(2, StudentFare);
        var summary = await seats.SubmitAsync(oldTicket, rate: 0, newTicket);
        await seats.ConfirmPaymentAsync(summary.MaBienBan);

        Assert.Equal(BusinessError.NotEnoughCash, await CatchBusinessErrorAsync(() => seats.ApproveAsync(summary.MaBienBan)));

        Assert.Single(await seats.ReadPaymentsAsync());
        Assert.Equal(TrangThaiVe.DaIn, (await seats.ReadTicketAsync(oldTicket)).TrangThaiVe);
        Assert.Equal(TrangThaiVe.GiuTam, (await seats.ReadTicketAsync(newTicket)).TrangThaiVe);
        Assert.Equal(TrangThaiCho.GiuTam, (await seats.ReadSeatAsync(SeatId(2))).TrangThaiCho);
    }

    [SqlServerFact]
    public async Task New_ticket_must_be_held_and_belong_to_one_record_only()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var firstTicket = await seats.SellTicketAsync(1);
        var secondTicket = await seats.SellTicketAsync(2);
        Assert.Equal(BusinessError.NewTicketNotUsable, await CatchBusinessErrorAsync(() => seats.SubmitAsync(firstTicket, newTicketId: secondTicket)));

        var newTicket = await seats.IssueHeldTicketAsync(3);
        await seats.SubmitAsync(firstTicket, newTicketId: newTicket);
        Assert.Equal(BusinessError.NewTicketNotUsable, await CatchBusinessErrorAsync(() => seats.SubmitAsync(secondTicket, newTicketId: newTicket)));
    }

    private static async Task<string> IssueOnAsync(SeatTestContext seats, string seatId)
    {
        var hold = await seats.HoldAsync(seatId);
        return (await seats.IssueAsync(CreateRequest(hold.HeldSeats[0])))[0].MaVe;
    }

    private static Task PayDirectlyAsync(SeatTestContext seats, string ticketId) =>
        seats.UseAsync((PaymentService service) => service.PayAsync(new([ticketId], PhuongThucTT.TienMat, null)));
}
