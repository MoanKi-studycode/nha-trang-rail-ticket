using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class AuditLogQueryService(IAppDbContextFactory contextFactory, ICurrentEmployeeAccessor currentEmployee)
{
    public const int PageSize = 30;
    public const int MaxPage = 10_000;

    public static IReadOnlyList<string> Actions { get; } =
    [
        AuditLog.ExchangePaymentConfirmed,
        AuditLog.ExchangeReturnApproved,
        AuditLog.ExchangeReturnRejected,
        AuditLog.DamagedTicketReplaced
    ];

    public async Task<AuditLogPage> SearchAsync(AuditLogSearch search, CancellationToken cancellationToken = default)
    {
        await currentEmployee.RequireRoleAsync(VaiTro.TrucBan);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var entries = context.NhatKyHeThong.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search.HanhDong))
        {
            entries = entries.Where(entry => entry.HanhDong == search.HanhDong);
        }

        if (!string.IsNullOrWhiteSpace(search.KhoaBanGhi))
        {
            var recordId = search.KhoaBanGhi.Trim();
            entries = entries.Where(entry => entry.KhoaBanGhi.Contains(recordId));
        }

        if (search.Ngay is { } date && date > DateOnly.MinValue && date < DateOnly.MaxValue)
        {
            var (start, end) = TimeProviderExtensions.GetUtcRangeOfVietnamDay(date);
            entries = entries.Where(entry => entry.ThoiGian >= start && entry.ThoiGian < end);
        }

        var page = Math.Clamp(search.Trang, 1, MaxPage);
        var rows = await entries
            .OrderByDescending(entry => entry.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize + 1)
            .Select(entry => new
            {
                entry.Id,
                entry.ThoiGian,
                HoTenNV = entry.NhanVien == null ? null : entry.NhanVien.HoTenNV,
                entry.HanhDong,
                entry.KhoaBanGhi,
                entry.DuLieuCu,
                entry.DuLieuMoi
            })
            .ToListAsync(cancellationToken);

        return new AuditLogPage(
            [.. rows.Take(PageSize).Select(row => new AuditLogEntry(
                row.Id,
                row.ThoiGian,
                row.HoTenNV,
                row.HanhDong,
                row.KhoaBanGhi,
                AuditLog.ReadFields(row.DuLieuCu, row.DuLieuMoi)))],
            page,
            rows.Count > PageSize);
    }
}
