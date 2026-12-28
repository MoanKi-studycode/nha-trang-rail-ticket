using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Exchanges;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;

namespace NhaTrangRailTicket.IntegrationTests.Tickets;

public class DamagedTicketServiceTests
{
    [SqlServerFact]
    public async Task Damaged_ticket_is_replaced_without_touching_money_or_seat()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        var damagedId = await seats.SellTicketAsync(1, policy: StudentFare);

        seats.Employee.SignInAsSupervisor();
        var replacement = await ReplaceAsync(seats, damagedId, " Kẹt máy in ");

        var damaged = await seats.ReadTicketAsync(damagedId);
        var valid = await seats.ReadTicketAsync(replacement.MaVeMoi);
        Assert.Equal((TrangThaiVe.PhoiHong, TrangThaiVe.DaIn), (damaged.TrangThaiVe, valid.TrangThaiVe));
        Assert.Equal(
            (damaged.MaCho, damaged.MaHanhKhach, damaged.MaChinhSach, damaged.MaGiaoDich, damaged.MaDatCho, damaged.MaTraCuuHoaDon, damaged.MaNhanVien),
            (valid.MaCho, valid.MaHanhKhach, valid.MaChinhSach, valid.MaGiaoDich, valid.MaDatCho, valid.MaTraCuuHoaDon, valid.MaNhanVien));
        Assert.Equal((damaged.GiaVeGoc, damaged.TienGiamGia, damaged.ThanhTien), (valid.GiaVeGoc, valid.TienGiamGia, valid.ThanhTien));
        Assert.Contains(valid.MaVe, valid.ChuoiQRCode);
        Assert.Equal(TrangThaiCho.DaBan, (await seats.ReadSeatAsync(SeatTestContext.SeatId(1))).TrangThaiCho);
        Assert.Equal(225_000m, Assert.Single(await seats.ReadPaymentsAsync()).SoTienThanhToan);

        var entry = Assert.Single(await seats.ReadAuditLogAsync(damagedId));
        Assert.Equal(("Ghi nhận phôi hỏng", "VETAU", "NV-TRUCBAN"), (entry.HanhDong, entry.TenBang, entry.MaNhanVien));
        Assert.Contains(valid.MaVe, entry.DuLieuMoi);
        Assert.Contains("\"Kẹt máy in\"", entry.DuLieuMoi);

        seats.Employee.SignInAsSeller();
        var report = await seats.UseAsync((ShiftService service) => service.GetCurrentAsync());
        Assert.Equal((225_000m, 1), (report!.Totals.TongThu, report.Totals.SoLuongVeHong));
        Assert.Equal(
            BusinessError.TicketNotPrintable,
            await CatchBusinessErrorAsync(() => seats.UseAsync((BoardingPassService service) => service.CreatePdfAsync([damagedId]))));
        Assert.NotEmpty(await seats.UseAsync((BoardingPassService service) => service.CreatePdfAsync([valid.MaVe])));
    }

    [SqlServerFact]
    public async Task Only_valid_tickets_of_an_open_shift_can_be_replaced_once()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        var damagedId = await seats.SellTicketAsync(1);
        var recordedId = await seats.SellTicketAsync(2);
        var record = await seats.SubmitAsync(recordedId);
        var unpaidId = await seats.IssueHeldTicketAsync(3);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => ReplaceAsync(seats, damagedId));

        seats.Employee.SignInAsSupervisor();
        await Assert.ThrowsAsync<ArgumentException>(() => ReplaceAsync(seats, damagedId, " "));
        foreach (var ticketId in new[] { unpaidId, recordedId, "VE-KHONG-CO" })
        {
            Assert.Equal(BusinessError.TicketNotReplaceable, await CatchBusinessErrorAsync(() => ReplaceAsync(seats, ticketId)));
        }

        var outcomes = await ExchangeScenario.RunTogetherAsync(() => ReplaceAsync(seats, damagedId), () => ReplaceAsync(seats, damagedId));
        Assert.Equal([null, BusinessError.TicketNotReplaceable], outcomes.Order());

        await seats.RejectAsync(record.MaBienBan);
        await CloseShiftAsync(seats);
        seats.Employee.SignInAsSupervisor();
        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => ReplaceAsync(seats, recordedId)));
    }

    private static async Task CloseShiftAsync(SeatTestContext seats)
    {
        seats.Clock.Advance(SeatReservationService.HoldDuration);
        await seats.ReleaseExpiredAsync();
        var payments = await seats.ReadPaymentsAsync();
        seats.Employee.SignInAsAccountant();
        var report = await seats.UseAsync(async (ShiftService service) =>
        {
            await service.ReconcileAsync(ShiftId, [.. payments.Select(payment => payment.MaGiaoDich)]);
            return await service.CloseAsync(ShiftId);
        });
        Assert.Equal((500_000m, 1), (report.Totals.TongThu, report.Totals.SoLuongVeHong));
    }

    private static Task<TicketReplacement> ReplaceAsync(SeatTestContext seats, string ticketId, string reason = "Rách phôi") =>
        seats.UseAsync((DamagedTicketService service) => service.ReplaceAsync(ticketId, reason));
}
