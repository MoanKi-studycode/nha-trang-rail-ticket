using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class TicketLookupService(IAppDbContextFactory contextFactory, ICurrentEmployeeAccessor currentEmployee, TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<TicketLookupResult>> FindAsync(string code, CancellationToken cancellationToken = default)
    {
        await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe, VaiTro.TrucBan);
        var trimmedCode = code.Trim();
        if (trimmedCode.Length == 0)
        {
            return [];
        }

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var tickets = await context.GetTicketDetailsAsync(
            ticket => ticket.MaVe == trimmedCode || ticket.MaDatCho == trimmedCode || ticket.MaTraCuuHoaDon == trimmedCode,
            cancellationToken);
        var ticketIds = tickets.Select(ticket => ticket.MaVe).ToArray();
        var idsWithRecord = await context.BienBanDoiTra
            .Where(record => ticketIds.Contains(record.MaVe))
            .Select(record => record.MaVe)
            .ToListAsync(cancellationToken);
        var vietnamTime = TimeProviderExtensions.ToVietnamTime(timeProvider.GetUtcNowInSeconds());

        return [.. tickets.Select(ticket => new TicketLookupResult(
            ticket,
            idsWithRecord.Contains(ticket.MaVe),
            QuyTacChuyenTau.DaKhoiHanh(ticket.NgayKhoiHanh, ticket.GioXuatPhat, vietnamTime)))];
    }
}
