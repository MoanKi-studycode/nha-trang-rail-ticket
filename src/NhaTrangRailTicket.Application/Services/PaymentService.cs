using System.Data;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class PaymentService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    IPaymentGateway paymentGateway,
    IInvoiceService invoiceService,
    SeatStateNotifier notifier,
    TimeProvider timeProvider)
{
    public async Task<BankTransferRequest> CreateTransferRequestAsync(
        IReadOnlyCollection<string> ticketIds,
        CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var tickets = await FindPayableTicketsAsync(context, ticketIds, employee.MaNhanVien, cancellationToken);

        return await paymentGateway.CreateTransferRequestAsync(CalculateTotal(tickets), cancellationToken);
    }

    public async Task<PaymentReceipt> PayAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        if (request.PhuongThucTT != PhuongThucTT.ChuyenKhoanQR && request.MaThamChieuNH is not null)
        {
            throw new ArgumentException("Chỉ chuyển khoản QR mới có mã tham chiếu.", nameof(request));
        }

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var shift = await LockOpenShiftAsync(context, employee.MaNhanVien, cancellationToken);
        var seats = await LockTicketSeatsAsync(context, request.TicketIds, cancellationToken);
        var tickets = await FindPayableTicketsAsync(context, request.TicketIds, employee.MaNhanVien, cancellationToken);
        var now = timeProvider.GetUtcNowInSeconds();
        EnsureSeatsAreStillHeld(seats.Values, now);

        var total = CalculateTotal(tickets);
        if (request.PhuongThucTT == PhuongThucTT.ChuyenKhoanQR)
        {
            await EnsureTransferIsUsableAsync(context, request.MaThamChieuNH, total, cancellationToken);
        }

        var payment = new GiaoDichThanhToan
        {
            MaGiaoDich = RecordId.Create("GD"),
            MaCaTruc = shift.MaCaTruc,
            PhuongThucTT = request.PhuongThucTT,
            SoTienThanhToan = total,
            MaThamChieuNH = request.MaThamChieuNH,
            ThoiGianGiaoDich = now,
            TrangThaiDoiSoat = TrangThaiDoiSoat.ChuaDoiSoat
        };
        context.GiaoDichThanhToan.Add(payment);
        var paidTickets = await MarkAsPaidAsync(tickets, payment, cancellationToken);
        MarkAsSold(seats.Values);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        notifier.Publish(seats.Values);

        return new PaymentReceipt(payment.MaGiaoDich, payment.PhuongThucTT, total, payment.MaThamChieuNH, paidTickets);
    }

    private static async Task<CaTruc> LockOpenShiftAsync(IAppDbContext context, string employeeId, CancellationToken cancellationToken)
    {
        var shiftId = await context.CaTruc
            .Where(shift => shift.MaNV_BanVe == employeeId && shift.TrangThaiChotCa == TrangThaiChotCa.DangMo)
            .OrderByDescending(shift => shift.GioBatDau)
            .Select(shift => shift.MaCaTruc)
            .FirstOrDefaultAsync(cancellationToken);
        if (shiftId is not null)
        {
            var shift = await context.LockShiftAsync(shiftId, cancellationToken);
            if (QuyTacCaTruc.DangMoHopLe(shift))
            {
                return shift;
            }
        }

        throw new BusinessRuleException(BusinessError.NoOpenShift, "Bạn không có ca đang mở nên không thu tiền được.");
    }

    private static async Task<Dictionary<string, ChoNgoi>> LockTicketSeatsAsync(
        IAppDbContext context,
        IReadOnlyCollection<string> ticketIds,
        CancellationToken cancellationToken)
    {
        var seatIds = await context.VeTau
            .Where(ticket => ticketIds.Contains(ticket.MaVe))
            .Select(ticket => ticket.MaCho)
            .Distinct()
            .ToListAsync(cancellationToken);

        return await context.LockSeatsAsync(seatIds, cancellationToken);
    }

    private static async Task<List<VeTau>> FindPayableTicketsAsync(
        IAppDbContext context,
        IReadOnlyCollection<string> ticketIds,
        string employeeId,
        CancellationToken cancellationToken)
    {
        var requestedIds = ticketIds.Distinct().ToArray();
        if (requestedIds.Length == 0)
        {
            throw new ArgumentException("Phải chọn ít nhất một vé.", nameof(ticketIds));
        }

        var tickets = await context.VeTau
            .Where(ticket => requestedIds.Contains(ticket.MaVe)
                && ticket.MaNhanVien == employeeId
                && ticket.TrangThaiVe == TrangThaiVe.GiuTam)
            .ToListAsync(cancellationToken);

        return tickets.Count == requestedIds.Length
            ? tickets
            : throw new BusinessRuleException(BusinessError.TicketNotPayable, "Có vé không còn ở trạng thái giữ tạm hoặc không do bạn lập.");
    }

    private static void EnsureSeatsAreStillHeld(IEnumerable<ChoNgoi> seats, DateTime now)
    {
        if (seats.FirstOrDefault(seat => !QuyTacChoNgoi.DangDuocGiu(seat, now)) is { } lostSeat)
        {
            throw new BusinessRuleException(BusinessError.SeatHoldLost, $"Chỗ {lostSeat.MaCho} đã hết hạn giữ, không thu tiền được.");
        }
    }

    private static decimal CalculateTotal(IEnumerable<VeTau> tickets)
    {
        var total = tickets.Sum(ticket => ticket.ThanhTien);

        return total > 0
            ? total
            : throw new BusinessRuleException(BusinessError.NothingToCollect, "Tổng tiền bằng 0 nên không lập giao dịch.");
    }

    private async Task EnsureTransferIsUsableAsync(
        IAppDbContext context,
        string? reference,
        decimal total,
        CancellationToken cancellationToken)
    {
        if (reference is null || !await paymentGateway.IsTransferRequestValidAsync(reference, total, cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.TransferRequestInvalid, "Mã QR không khớp với số tiền của các vé, hãy tạo mã mới.");
        }

        if (await context.GiaoDichThanhToan.AnyAsync(payment => payment.MaThamChieuNH == reference, cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.TransferAlreadyUsed, "Mã QR này đã được dùng cho một giao dịch khác.");
        }
    }

    private async Task<List<PaidTicket>> MarkAsPaidAsync(
        IEnumerable<VeTau> tickets,
        GiaoDichThanhToan payment,
        CancellationToken cancellationToken)
    {
        var paidTickets = new List<PaidTicket>();
        foreach (var ticket in tickets)
        {
            var lookupCode = await invoiceService.IssueLookupCodeAsync(ticket.MaVe, ticket.ThanhTien, cancellationToken);
            ticket.MaGiaoDich = payment.MaGiaoDich;
            ticket.MaTraCuuHoaDon = lookupCode;
            ticket.TrangThaiVe = TrangThaiVe.DaIn;
            paidTickets.Add(new PaidTicket(ticket.MaVe, lookupCode));
        }

        return paidTickets;
    }

    private static void MarkAsSold(IEnumerable<ChoNgoi> seats)
    {
        foreach (var seat in seats)
        {
            seat.TrangThaiCho = TrangThaiCho.DaBan;
            seat.GiuTamHetHan = null;
        }
    }
}
