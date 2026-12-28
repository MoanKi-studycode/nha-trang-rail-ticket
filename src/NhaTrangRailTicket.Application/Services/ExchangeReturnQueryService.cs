using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class ExchangeReturnQueryService(IAppDbContextFactory contextFactory, ICurrentEmployeeAccessor currentEmployee, TimeProvider timeProvider)
{
    public const int MaxListedRecords = 30;

    public async Task<IReadOnlyList<ExchangeReturnRecord>> GetRecentAsync(CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe, VaiTro.TrucBan);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var records = await context.BienBanDoiTra
            .AsNoTracking()
            .Include(record => record.NhanVien)
            .Where(record => employee.VaiTro == VaiTro.TrucBan || record.MaNhanVien == employee.MaNhanVien)
            .OrderByDescending(record => record.TrangThaiPheDuyet == TrangThaiPheDuyet.ChoDuyet)
            .ThenByDescending(record => record.ThoiGianYeuCau)
            .ThenBy(record => record.MaBienBan)
            .Take(MaxListedRecords)
            .ToListAsync(cancellationToken);
        var ticketIds = records.SelectMany(record => new[] { record.MaVe, record.MaVeMoi }).OfType<string>().ToArray();
        var tickets = (await context.GetTicketDetailsAsync(ticket => ticketIds.Contains(ticket.MaVe), cancellationToken))
            .ToDictionary(ticket => ticket.MaVe);
        var confirmations = await context.FindLatestPaymentConfirmationsAsync(
            [.. records.Select(record => record.MaBienBan)],
            cancellationToken);
        var now = timeProvider.GetUtcNowInSeconds();

        return [.. records.Select(record => Describe(
            record,
            tickets[record.MaVe],
            record.MaVeMoi is null ? null : tickets[record.MaVeMoi],
            confirmations.GetValueOrDefault(record.MaBienBan),
            now))];
    }

    private static ExchangeReturnRecord Describe(
        BienBanDoiTra record,
        TicketDetails oldTicket,
        TicketDetails? newTicket,
        ExchangePaymentConfirmation? confirmation,
        DateTime now) => new(
            record.MaBienBan,
            record.LoaiYeuCau,
            record.TrangThaiPheDuyet,
            record.NhanVien.HoTenNV,
            record.ThoiGianYeuCau,
            record.LyDo,
            record.TyLeKhauTru,
            record.SoTienKhauTru,
            record.SoTienHoanTra,
            oldTicket,
            newTicket,
            confirmation is not null && confirmation.MaVeMoi == newTicket?.MaVe ? confirmation.PhuongThucTT : null,
            newTicket is { TrangThaiVe: TrangThaiVe.GiuTam } && newTicket.GiuTamHetHan > now);
}
