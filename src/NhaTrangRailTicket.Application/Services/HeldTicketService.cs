using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class HeldTicketService(IAppDbContextFactory contextFactory, ICurrentEmployeeAccessor currentEmployee, TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<HeldTicket>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        var now = timeProvider.GetUtcNowInSeconds();
        await using var context = await contextFactory.CreateAsync(cancellationToken);

        return await context.VeTau
            .Where(ticket => ticket.MaNhanVien == employee.MaNhanVien
                && ticket.TrangThaiVe == TrangThaiVe.GiuTam
                && ticket.ChoNgoi.TrangThaiCho == TrangThaiCho.GiuTam
                && ticket.ChoNgoi.GiuTamHetHan > now
                && !context.BienBanDoiTra.Any(record => record.MaVeMoi == ticket.MaVe
                    && record.TrangThaiPheDuyet == TrangThaiPheDuyet.ChoDuyet))
            .OrderBy(ticket => ticket.NgayGioLap)
            .ThenBy(ticket => ticket.MaDatCho)
            .ThenBy(ticket => ticket.ChoNgoi.ToaXe.SoToa)
            .ThenBy(ticket => ticket.ChoNgoi.SoCho)
            .Select(ticket => new HeldTicket(
                ticket.MaVe,
                ticket.MaDatCho,
                ticket.HanhKhach.HoTen,
                ticket.ChuyenTau.MacTau,
                ticket.ChuyenTau.GaDi,
                ticket.ChuyenTau.GaDen,
                ticket.ChuyenTau.NgayKhoiHanh,
                ticket.ChuyenTau.GioXuatPhat,
                ticket.ChoNgoi.ToaXe.SoToa,
                ticket.ChoNgoi.SoCho,
                ticket.ChinhSachUuDai.TenDoiTuong,
                ticket.ThanhTien,
                ticket.ChoNgoi.GiuTamHetHan!.Value))
            .ToListAsync(cancellationToken);
    }
}
