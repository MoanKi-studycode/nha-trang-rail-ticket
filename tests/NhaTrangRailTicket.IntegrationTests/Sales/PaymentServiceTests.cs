using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Seats;
using NhaTrangRailTicket.IntegrationTests.Support;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;
using static NhaTrangRailTicket.IntegrationTests.Seats.SeatTestContext;

namespace NhaTrangRailTicket.IntegrationTests.Sales;

public class PaymentServiceTests
{
    [SqlServerFact]
    public async Task Single_cash_ticket_is_printed_and_seat_is_sold()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var tickets = await seats.HoldAndIssueAsync((1, StudentFare));
        var received = new List<SeatState>();
        using var screen = seats.Notifier.Subscribe(CarriageId, received.Add);

        var receipt = await seats.PayAsync(tickets);

        Assert.Equal(225_000, receipt.SoTienThanhToan);
        Assert.Null(receipt.MaThamChieuNH);
        Assert.Equal([new SeatState(CarriageId, SeatId(1), TrangThaiCho.DaBan, null)], received);

        await using var context = seats.CreateDbContext();
        var payment = await context.GiaoDichThanhToan.SingleAsync();
        Assert.Equal(receipt.MaGiaoDich, payment.MaGiaoDich);
        Assert.Equal(ShiftId, payment.MaCaTruc);
        Assert.Equal(225_000, payment.SoTienThanhToan);
        Assert.Equal(TrangThaiDoiSoat.ChuaDoiSoat, payment.TrangThaiDoiSoat);
        var ticket = await context.VeTau.Include(candidate => candidate.ChoNgoi).SingleAsync();
        Assert.Equal(TrangThaiVe.DaIn, ticket.TrangThaiVe);
        Assert.Equal(payment.MaGiaoDich, ticket.MaGiaoDich);
        Assert.Matches("^HD-MOCK-[0-9A-Z]{6}$", ticket.MaTraCuuHoaDon);
        Assert.Equal(TrangThaiCho.DaBan, ticket.ChoNgoi.TrangThaiCho);
        Assert.Null(ticket.ChoNgoi.GiuTamHetHan);
    }

    [SqlServerFact]
    public async Task Group_of_three_is_paid_by_one_qr_transaction()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var tickets = await seats.HoldAndIssueAsync((1, FullFare), (2, StudentFare), (3, ChildFare));
        const decimal expectedTotal = 250_000 + 225_000 + 187_500;

        var transfer = await seats.RequestTransferAsync(tickets);
        Assert.Equal(expectedTotal, transfer.SoTien);
        Assert.Matches("^MOCK-20260101-[0-9A-Z]{6}$", transfer.MaThamChieuNH);
        Assert.Equal($"VIETQR-MOCK|{transfer.MaThamChieuNH}|662500|VND", transfer.QrContent);
        Assert.Equal(0, await CountPaymentsAsync(seats));

        var receipt = await seats.PayAsync(tickets, PhuongThucTT.ChuyenKhoanQR, transfer.MaThamChieuNH);

        await using var context = seats.CreateDbContext();
        var payment = await context.GiaoDichThanhToan.Include(candidate => candidate.DanhSachVeTau).SingleAsync();
        Assert.Equal(expectedTotal, payment.SoTienThanhToan);
        Assert.Equal(expectedTotal, payment.DanhSachVeTau.Sum(ticket => ticket.ThanhTien));
        Assert.Equal(transfer.MaThamChieuNH, payment.MaThamChieuNH);
        Assert.Equal(3, payment.DanhSachVeTau.Count);
        Assert.All(payment.DanhSachVeTau, ticket => Assert.Equal(TrangThaiVe.DaIn, ticket.TrangThaiVe));
        Assert.Equal(3, receipt.Tickets.Select(ticket => ticket.MaTraCuuHoaDon).Distinct().Count());
    }

    [SqlServerFact]
    public async Task Expired_hold_cannot_be_paid()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var tickets = await seats.HoldAndIssueAsync((1, FullFare));

        seats.Clock.Advance(SeatReservationService.HoldDuration);
        Assert.Equal(BusinessError.SeatHoldLost, await CatchBusinessErrorAsync(() => seats.PayAsync(tickets)));
        Assert.Equal(TrangThaiVe.GiuTam, await seats.ReadTicketStatusAsync(SeatId(1)));

        await seats.ReleaseExpiredAsync();
        Assert.Equal(BusinessError.TicketNotPayable, await CatchBusinessErrorAsync(() => seats.PayAsync(tickets)));
        Assert.Equal(0, await CountPaymentsAsync(seats));
    }

    [SqlServerFact]
    public async Task Missing_or_closed_shift_cannot_take_money()
    {
        await using var seats = await CreateAsync();
        var tickets = await seats.HoldAndIssueAsync((1, FullFare));
        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => seats.PayAsync(tickets)));

        await seats.OpenShiftAsync();
        await using (var context = seats.CreateDbContext())
        {
            await CloseShiftAsync(context);
        }

        Assert.Equal(BusinessError.NoOpenShift, await CatchBusinessErrorAsync(() => seats.PayAsync(tickets)));
        Assert.Equal(0, await CountPaymentsAsync(seats));
        Assert.Equal(TrangThaiCho.GiuTam, (await seats.ReadSeatAsync(SeatId(1))).TrangThaiCho);
    }

    [SqlServerFact]
    public async Task Payment_waits_for_shift_being_closed_and_is_then_rejected()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var tickets = await seats.HoldAndIssueAsync((1, FullFare));

        await using var accountant = seats.CreateDbContext();
        await using var closing = await accountant.Database.BeginTransactionAsync();
        await CloseShiftAsync(accountant);
        var payment = Task.Run(() => CatchBusinessErrorAsync(() => seats.PayAsync(tickets)));

        Assert.NotSame(payment, await Task.WhenAny(payment, Task.Delay(TimeSpan.FromSeconds(1))));
        await closing.CommitAsync();

        Assert.Equal(BusinessError.NoOpenShift, await payment);
        Assert.Equal(0, await CountPaymentsAsync(seats));
    }

    [SqlServerFact]
    public async Task Pressing_pay_repeatedly_collects_money_once()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var tickets = await seats.HoldAndIssueAsync((1, FullFare), (2, FullFare));

        var attempts = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Task.Run(async () =>
        {
            try
            {
                await seats.PayAsync(tickets);
                return (BusinessError?)null;
            }
            catch (BusinessRuleException exception)
            {
                return exception.Error;
            }
        })));

        Assert.Single(attempts, error => error is null);
        Assert.Equal(4, attempts.Count(error => error == BusinessError.TicketNotPayable));
        Assert.Equal(1, await CountPaymentsAsync(seats));
    }

    [SqlServerFact]
    public async Task Qr_reference_must_match_amount_and_is_used_once()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        var firstTicket = await seats.HoldAndIssueAsync((1, FullFare));
        var secondTicket = await seats.HoldAndIssueAsync((2, FullFare));
        var studentTicket = await seats.HoldAndIssueAsync((3, StudentFare));
        var reference = (await seats.RequestTransferAsync(firstTicket)).MaThamChieuNH;

        foreach (var (ticket, invalidReference) in new[] { (firstTicket, null), (firstTicket, "MOCK-20260101-KHONGCO"), (studentTicket, reference) })
        {
            Assert.Equal(BusinessError.TransferRequestInvalid, await CatchBusinessErrorAsync(() =>
                seats.PayAsync(ticket, PhuongThucTT.ChuyenKhoanQR, invalidReference)));
        }

        await seats.PayAsync(firstTicket, PhuongThucTT.ChuyenKhoanQR, reference);
        Assert.Equal(BusinessError.TransferAlreadyUsed, await CatchBusinessErrorAsync(() =>
            seats.PayAsync(secondTicket, PhuongThucTT.ChuyenKhoanQR, reference)));
        await Assert.ThrowsAsync<ArgumentException>(() => seats.PayAsync(secondTicket, PhuongThucTT.POS, reference));
        Assert.Null((await seats.PayAsync(secondTicket, PhuongThucTT.POS)).MaThamChieuNH);
        Assert.Equal(2, await CountPaymentsAsync(seats));
    }

    [SqlServerFact]
    public async Task Seller_cannot_collect_for_tickets_of_another_seller()
    {
        await using var seats = await CreateAsync();
        var tickets = await seats.HoldAndIssueAsync((1, FullFare));
        await using (var context = seats.CreateDbContext())
        {
            context.Add(SampleEmployees.Create(VaiTro.NhanVienBanVe));
            await context.SaveChangesAsync();
        }

        seats.Employee.EmployeeId = SampleEmployees.Create(VaiTro.NhanVienBanVe).MaNhanVien;
        await seats.OpenShiftAsync(seats.Employee.EmployeeId);
        var ownTickets = await seats.HoldAndIssueAsync((2, FullFare));

        Assert.Equal(BusinessError.TicketNotPayable, await CatchBusinessErrorAsync(() => seats.PayAsync(ownTickets.Concat(tickets))));
        Assert.Equal(0, await CountPaymentsAsync(seats));
        Assert.Equal(250_000, (await seats.PayAsync(ownTickets)).SoTienThanhToan);
    }

    [SqlServerFact]
    public async Task Free_ticket_and_wrong_role_create_no_transaction()
    {
        await using var seats = await CreateAsync();
        await seats.OpenShiftAsync();
        await using (var context = seats.CreateDbContext())
        {
            await context.ChoNgoi.Where(seat => seat.MaCho == SeatId(1)).ExecuteUpdateAsync(update => update.SetProperty(seat => seat.DonGiaGoc, 0));
        }

        var freeTicket = await seats.HoldAndIssueAsync((1, FullFare));
        Assert.Equal(BusinessError.NothingToCollect, await CatchBusinessErrorAsync(() => seats.PayAsync(freeTicket)));

        await using var supervisor = await CreateAsync(VaiTro.TrucBan);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => supervisor.PayAsync(freeTicket));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => supervisor.RequestTransferAsync(freeTicket));
    }

    private static async Task CloseShiftAsync(DbContext context)
    {
        var shift = await context.Set<CaTruc>().SingleAsync();
        shift.TrangThaiChotCa = TrangThaiChotCa.DaChotBanGiao;
        shift.MaNV_KeToan = "NV-KETOAN";
        shift.GioKetThuc = shift.GioBatDau.AddHours(8);
        await context.SaveChangesAsync();
    }

    private static async Task<int> CountPaymentsAsync(SeatTestContext seats)
    {
        await using var context = seats.CreateDbContext();
        return await context.GiaoDichThanhToan.CountAsync();
    }
}
