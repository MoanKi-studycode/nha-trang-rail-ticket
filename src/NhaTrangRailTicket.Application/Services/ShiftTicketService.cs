using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class ShiftTicketService(IAppDbContextFactory contextFactory, ICurrentEmployeeAccessor currentEmployee)
{
    public async Task<IReadOnlyList<ShiftTicket>> GetMineAsync(string shiftId, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);

        return await context.VeTau
            .Where(ticket => ticket.GiaoDichThanhToan!.MaCaTruc == shiftId
                && ticket.GiaoDichThanhToan.CaTruc.MaNV_BanVe == employee.MaNhanVien)
            .OrderByDescending(ticket => ticket.GiaoDichThanhToan!.ThoiGianGiaoDich)
            .ThenBy(ticket => ticket.MaDatCho)
            .ThenBy(ticket => ticket.ChoNgoi.ToaXe.SoToa)
            .ThenBy(ticket => ticket.ChoNgoi.SoCho)
            .ThenByDescending(ticket => ticket.NgayGioLap)
            .Select(ticket => new ShiftTicket(
                ticket.MaVe,
                ticket.HanhKhach.HoTen,
                ticket.ChuyenTau.MacTau,
                ticket.ChuyenTau.NgayKhoiHanh,
                ticket.ChuyenTau.GioXuatPhat,
                ticket.ChoNgoi.ToaXe.SoToa,
                ticket.ChoNgoi.SoCho,
                ticket.ThanhTien,
                ticket.GiaoDichThanhToan!.PhuongThucTT,
                ticket.GiaoDichThanhToan.ThoiGianGiaoDich,
                ticket.TrangThaiVe))
            .ToListAsync(cancellationToken);
    }
}
