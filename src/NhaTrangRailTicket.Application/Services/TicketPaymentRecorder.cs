using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class TicketPaymentRecorder(IPaymentGateway paymentGateway, IInvoiceService invoiceService)
{
    public async Task EnsurePaymentMethodIsUsableAsync(
        IAppDbContext context,
        PhuongThucTT method,
        string? reference,
        decimal total,
        CancellationToken cancellationToken)
    {
        if (method != PhuongThucTT.ChuyenKhoanQR)
        {
            if (reference is not null)
            {
                throw new ArgumentException("Chỉ chuyển khoản QR mới có mã tham chiếu.", nameof(reference));
            }

            return;
        }

        if (reference is null || !await paymentGateway.IsTransferRequestValidAsync(reference, total, cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.TransferRequestInvalid, "Mã QR không khớp với số tiền của các vé, hãy tạo mã mới.");
        }

        await EnsureReferenceIsUnusedAsync(context, reference, cancellationToken);
    }

    public async Task<PaymentReceipt> RecordAsync(
        IAppDbContext context,
        CaTruc shift,
        IReadOnlyCollection<VeTau> tickets,
        IEnumerable<ChoNgoi> seats,
        PhuongThucTT method,
        string? reference,
        DateTime now,
        CancellationToken cancellationToken)
    {
        if (reference is not null)
        {
            await EnsureReferenceIsUnusedAsync(context, reference, cancellationToken);
        }

        var payment = new GiaoDichThanhToan
        {
            MaGiaoDich = RecordId.Create("GD"),
            MaCaTruc = shift.MaCaTruc,
            PhuongThucTT = method,
            SoTienThanhToan = CalculateTotal(tickets),
            MaThamChieuNH = reference,
            ThoiGianGiaoDich = now,
            TrangThaiDoiSoat = TrangThaiDoiSoat.ChuaDoiSoat
        };
        context.GiaoDichThanhToan.Add(payment);
        var paidTickets = await MarkAsPaidAsync(tickets, payment, cancellationToken);
        MarkAsSold(seats);

        return new PaymentReceipt(payment.MaGiaoDich, method, payment.SoTienThanhToan, reference, paidTickets);
    }

    public static decimal CalculateTotal(IEnumerable<VeTau> tickets)
    {
        var total = tickets.Sum(ticket => ticket.ThanhTien);

        return total > 0
            ? total
            : throw new BusinessRuleException(BusinessError.NothingToCollect, "Tổng tiền bằng 0 nên không lập giao dịch.");
    }

    private static async Task EnsureReferenceIsUnusedAsync(IAppDbContext context, string reference, CancellationToken cancellationToken)
    {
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
