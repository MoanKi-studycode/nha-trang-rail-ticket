using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class BoardingPassService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    ITicketPdfGenerator pdfGenerator)
{
    public async Task<byte[]> CreatePdfAsync(IReadOnlyCollection<string> ticketIds, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        var requestedIds = ticketIds.Distinct().ToArray();
        if (requestedIds.Length == 0)
        {
            throw new ArgumentException("Phải chọn ít nhất một vé.", nameof(ticketIds));
        }

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var boardingPasses = await context.VeTau
            .Where(ticket => requestedIds.Contains(ticket.MaVe)
                && ticket.MaNhanVien == employee.MaNhanVien
                && ticket.TrangThaiVe == TrangThaiVe.DaIn)
            .OrderBy(ticket => ticket.ChoNgoi.ToaXe.SoToa)
            .ThenBy(ticket => ticket.ChoNgoi.SoCho)
            .Select(ticket => new BoardingPass(
                ticket.MaVe,
                ticket.MaDatCho,
                ticket.MaTraCuuHoaDon,
                ticket.ChuoiQRCode,
                ticket.HanhKhach.HoTen,
                ticket.HanhKhach.LoaiGiayTo,
                ticket.HanhKhach.SoGiayTo_NgaySinh,
                ticket.ChuyenTau.MacTau,
                ticket.ChuyenTau.GaDi,
                ticket.ChuyenTau.GaDen,
                ticket.ChuyenTau.NgayKhoiHanh,
                ticket.ChuyenTau.GioXuatPhat,
                ticket.ChoNgoi.ToaXe.SoToa,
                QuyTacToaXe.MoTa(ticket.ChoNgoi.ToaXe.LoaiToa, ticket.ChoNgoi.ToaXe.SoLuongCho),
                ticket.ChoNgoi.SoCho,
                ticket.ChoNgoi.ViTriTang,
                ticket.ChinhSachUuDai.TenDoiTuong,
                ticket.GiaVeGoc,
                ticket.TienGiamGia,
                ticket.ThanhTien))
            .ToListAsync(cancellationToken);

        return boardingPasses.Count == requestedIds.Length
            ? pdfGenerator.Generate(boardingPasses)
            : throw new BusinessRuleException(BusinessError.TicketNotPrintable, "Chỉ in được thẻ lên tàu cho vé đã thanh toán do bạn lập.");
    }
}
