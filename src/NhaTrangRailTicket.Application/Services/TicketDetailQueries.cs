using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Services;

internal static class TicketDetailQueries
{
    private static readonly Expression<Func<VeTau, TicketDetails>> ToDetails = ticket => new TicketDetails(
        ticket.MaVe,
        ticket.MaDatCho,
        ticket.HanhKhach.HoTen,
        ticket.ChinhSachUuDai.TenDoiTuong,
        ticket.ChuyenTau.MacTau,
        ticket.ChuyenTau.GaDi,
        ticket.ChuyenTau.GaDen,
        ticket.ChuyenTau.NgayKhoiHanh,
        ticket.ChuyenTau.GioXuatPhat,
        ticket.ChoNgoi.ToaXe.SoToa,
        ticket.ChoNgoi.SoCho,
        ticket.ThanhTien,
        ticket.TrangThaiVe,
        ticket.ChoNgoi.GiuTamHetHan);

    public static Task<List<TicketDetails>> GetTicketDetailsAsync(
        this IAppDbContext context,
        Expression<Func<VeTau, bool>> condition,
        CancellationToken cancellationToken) =>
        context.VeTau
            .Where(condition)
            .OrderBy(ticket => ticket.ChoNgoi.ToaXe.SoToa)
            .ThenBy(ticket => ticket.ChoNgoi.SoCho)
            .Select(ToDetails)
            .ToListAsync(cancellationToken);
}
