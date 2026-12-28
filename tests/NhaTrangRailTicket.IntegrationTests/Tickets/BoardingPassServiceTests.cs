using System.Text;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Sales;
using NhaTrangRailTicket.IntegrationTests.Seats;
using NhaTrangRailTicket.IntegrationTests.Support;
using static NhaTrangRailTicket.IntegrationTests.Sales.SalesScenario;

namespace NhaTrangRailTicket.IntegrationTests.Tickets;

public class BoardingPassServiceTests
{
    [SqlServerFact]
    public async Task Paid_group_gets_passes_with_ticket_snapshot_in_seat_order()
    {
        var generator = new RecordingPdfGenerator();
        await using var seats = await SeatTestContext.CreateAsync(configureServices: services => services.AddSingleton<ITicketPdfGenerator>(generator));
        await seats.OpenShiftAsync();
        var tickets = await seats.HoldAndIssueAsync((2, StudentFare), (1, FullFare));
        var receipt = await seats.PayAsync(tickets);

        Assert.Equal(RecordingPdfGenerator.Content, await CreatePdfAsync(seats, tickets));

        Assert.Equal([1, 2], generator.Received.Select(pass => pass.SoCho));
        var studentPass = generator.Received[1];
        Assert.Equal(("Khách Mẫu", "CCCD", "000000000000"), (studentPass.HoTen, studentPass.LoaiGiayTo, studentPass.SoGiayTo_NgaySinh));
        Assert.Equal(("SE2", "Nha Trang", "Hà Nội", new TimeOnly(5, 30)), (studentPass.MacTau, studentPass.GaDi, studentPass.GaDen, studentPass.GioXuatPhat));
        Assert.Equal((1, "NML56, ngồi mềm điều hòa", "T1"), (studentPass.SoToa, studentPass.MoTaToa, studentPass.ViTriTang));
        Assert.Equal(("Sinh viên", 250_000m, 25_000m, 225_000m), (studentPass.TenDoiTuong, studentPass.GiaVeGoc, studentPass.TienGiamGia, studentPass.ThanhTien));
        Assert.Contains(studentPass.MaVe, studentPass.ChuoiQRCode);
        Assert.Equal(receipt.Tickets.Single(ticket => ticket.MaVe == studentPass.MaVe).MaTraCuuHoaDon, studentPass.MaTraCuuHoaDon);
    }

    [SqlServerFact]
    public async Task Unpaid_foreign_or_unauthorized_tickets_are_not_printed()
    {
        await using var seats = await SeatTestContext.CreateAsync();
        await seats.OpenShiftAsync();
        var paid = await seats.HoldAndIssueAsync((1, FullFare));
        await seats.PayAsync(paid);
        var unpaid = await seats.HoldAndIssueAsync((2, FullFare));

        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(await CreatePdfAsync(seats, paid)));
        Assert.Equal(BusinessError.TicketNotPrintable, await CatchBusinessErrorAsync(() => CreatePdfAsync(seats, paid.Concat(unpaid))));

        seats.Employee.EmployeeId = "NV-KHAC";
        Assert.Equal(BusinessError.TicketNotPrintable, await CatchBusinessErrorAsync(() => CreatePdfAsync(seats, paid)));

        await using var accountant = await SeatTestContext.CreateAsync(VaiTro.KeToan);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreatePdfAsync(accountant, paid));
    }

    private static Task<byte[]> CreatePdfAsync(SeatTestContext seats, IEnumerable<IssuedTicket> tickets) =>
        seats.UseAsync((BoardingPassService service) => service.CreatePdfAsync([.. tickets.Select(ticket => ticket.MaVe)]));

    private sealed class RecordingPdfGenerator : ITicketPdfGenerator
    {
        public static readonly byte[] Content = [1, 2, 3];

        public IReadOnlyList<BoardingPass> Received { get; private set; } = [];

        public byte[] Generate(IReadOnlyList<BoardingPass> boardingPasses)
        {
            Received = boardingPasses;
            return Content;
        }
    }
}
