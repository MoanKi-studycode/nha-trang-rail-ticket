using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

internal sealed record PendingExchangeReturn(CaTruc Shift, BienBanDoiTra Record, LockedTickets Locked)
{
    public VeTau OldTicket => Locked.Tickets[Record.MaVe];

    public VeTau? NewTicket => Locked.Find(Record.MaVeMoi);

    public static async Task<PendingExchangeReturn> LockAsync(
        IAppDbContext context,
        string recordId,
        CancellationToken cancellationToken,
        string? replacementTicketId = null)
    {
        var sellerId = await context.BienBanDoiTra
            .Where(record => record.MaBienBan == recordId)
            .Select(record => record.MaNhanVien)
            .SingleOrDefaultAsync(cancellationToken) ?? throw NotPending();
        var shift = await context.LockOpenShiftAsync(sellerId, cancellationToken);
        var record = await context.BienBanDoiTra
            .SingleOrDefaultAsync(
                candidate => candidate.MaBienBan == recordId && candidate.TrangThaiPheDuyet == TrangThaiPheDuyet.ChoDuyet,
                cancellationToken) ?? throw NotPending();
        if (record.ThoiGianYeuCau < shift.GioBatDau)
        {
            throw new BusinessRuleException(BusinessError.NoOpenShift, "Biên bản được lập ở một ca khác với ca đang mở.");
        }

        var locked = await LockedTickets.LoadAsync(context, [record.MaVe, record.MaVeMoi, replacementTicketId], cancellationToken);

        return new PendingExchangeReturn(shift, record, locked);
    }

    public async Task<VeTau> RequireSellableNewTicketAsync(IAppDbContext context, DateTime now, CancellationToken cancellationToken)
    {
        if (NewTicket is not { TrangThaiVe: TrangThaiVe.GiuTam } ticket)
        {
            throw new BusinessRuleException(BusinessError.SeatHoldLost, "Vé mới đã hết hạn giữ, hãy giữ chỗ và lập vé mới khác.");
        }

        Locked.SeatOf(ticket).EnsureStillHeld(now);
        await context.EnsureTicketsCanBeSoldAsync([ticket], now, cancellationToken);

        return ticket;
    }

    public void ReleaseNewTicket()
    {
        if (NewTicket is { TrangThaiVe: TrangThaiVe.GiuTam } ticket)
        {
            ticket.TrangThaiVe = TrangThaiVe.DaHuy;
            Locked.SeatOf(ticket).Free();
        }
    }

    private static BusinessRuleException NotPending() =>
        new(BusinessError.ExchangeReturnNotPending, "Biên bản không tồn tại hoặc không còn chờ duyệt.");
}
