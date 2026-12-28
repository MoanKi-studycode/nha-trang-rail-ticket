using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Application.Services;

internal static class ExchangePaymentConfirmations
{
    public static async Task<Dictionary<string, ExchangePaymentConfirmation>> FindLatestPaymentConfirmationsAsync(
        this IAppDbContext context,
        IReadOnlyCollection<string> recordIds,
        CancellationToken cancellationToken)
    {
        var entries = await context.NhatKyHeThong
            .Where(entry => entry.HanhDong == AuditLog.ExchangePaymentConfirmed
                && entry.TenBang == AuditLog.ExchangeReturnTable
                && recordIds.Contains(entry.KhoaBanGhi))
            .OrderBy(entry => entry.Id)
            .Select(entry => new { entry.KhoaBanGhi, entry.DuLieuMoi })
            .ToListAsync(cancellationToken);
        var confirmations = new Dictionary<string, ExchangePaymentConfirmation>();
        foreach (var entry in entries)
        {
            confirmations[entry.KhoaBanGhi] = AuditLog.Read<ExchangePaymentConfirmation>(entry.DuLieuMoi)!;
        }

        return confirmations;
    }
}
