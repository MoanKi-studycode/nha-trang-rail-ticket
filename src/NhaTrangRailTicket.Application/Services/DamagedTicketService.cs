using System.Data;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class DamagedTicketService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    TimeProvider timeProvider)
{
    public const int MaxReasonLength = 200;

    public async Task<TicketReplacement> ReplaceAsync(string ticketId, string reason, CancellationToken cancellationToken = default)
    {
        var supervisor = await currentEmployee.RequireRoleAsync(VaiTro.TrucBan);
        var trimmedReason = reason.Trim();
        if (trimmedReason.Length is 0 or > MaxReasonLength)
        {
            throw new ArgumentException($"Lý do hỏng phôi phải có từ 1 đến {MaxReasonLength} ký tự.", nameof(reason));
        }

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var shiftId = await FindShiftIdAsync(context, ticketId, cancellationToken);
        await context.LockShiftAsync(shiftId, cancellationToken);
        var locked = await LockedTickets.LoadAsync(context, [ticketId], cancellationToken);
        var damagedTicket = locked.Find(ticketId) ?? throw NotReplaceable("Không tìm thấy vé này.");
        await EnsureReplaceableAsync(context, damagedTicket, cancellationToken);

        var now = timeProvider.GetUtcNowInSeconds();
        damagedTicket.TrangThaiVe = TrangThaiVe.PhoiHong;
        await context.SaveChangesAsync(cancellationToken);

        var newTicket = CreateReplacement(damagedTicket, now);
        context.VeTau.Add(newTicket);
        context.NhatKyHeThong.Add(AuditLog.Create(
            AuditLog.DamagedTicketReplaced,
            ticketId,
            supervisor.MaNhanVien,
            now,
            new { TrangThaiVe = TrangThaiVe.DaIn },
            new { damagedTicket.TrangThaiVe, MaVeMoi = newTicket.MaVe, LyDo = trimmedReason },
            AuditLog.TicketTable));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new TicketReplacement(ticketId, newTicket.MaVe);
    }

    private static async Task<string> FindShiftIdAsync(IAppDbContext context, string ticketId, CancellationToken cancellationToken) =>
        await context.VeTau
            .Where(ticket => ticket.MaVe == ticketId && ticket.GiaoDichThanhToan != null)
            .Select(ticket => ticket.GiaoDichThanhToan!.MaCaTruc)
            .SingleOrDefaultAsync(cancellationToken)
        ?? throw NotReplaceable("Chỉ ghi nhận phôi hỏng cho vé đã in.");

    private static async Task EnsureReplaceableAsync(IAppDbContext context, VeTau ticket, CancellationToken cancellationToken)
    {
        if (ticket.TrangThaiVe != TrangThaiVe.DaIn)
        {
            throw NotReplaceable("Chỉ ghi nhận phôi hỏng cho vé đã in.");
        }

        if (await context.BienBanDoiTra.AnyAsync(record => record.MaVe == ticket.MaVe, cancellationToken))
        {
            throw NotReplaceable("Vé đang có biên bản đổi, trả. Hãy xử lý biên bản trước.");
        }
    }

    private static VeTau CreateReplacement(VeTau damagedTicket, DateTime now)
    {
        var ticketId = RecordId.Create("VE");

        return new VeTau
        {
            MaVe = ticketId,
            MaChinhSach = damagedTicket.MaChinhSach,
            MaCho = damagedTicket.MaCho,
            MaChuyenTau = damagedTicket.MaChuyenTau,
            MaHanhKhach = damagedTicket.MaHanhKhach,
            MaGiaoDich = damagedTicket.MaGiaoDich,
            MaNhanVien = damagedTicket.MaNhanVien,
            MaDatCho = damagedTicket.MaDatCho,
            MaTraCuuHoaDon = damagedTicket.MaTraCuuHoaDon,
            ChuoiQRCode = TicketQrCode.Create(ticketId, damagedTicket.MaChuyenTau, damagedTicket.MaCho),
            GiaVeGoc = damagedTicket.GiaVeGoc,
            TienGiamGia = damagedTicket.TienGiamGia,
            ThanhTien = damagedTicket.ThanhTien,
            NgayGioLap = now,
            TrangThaiVe = TrangThaiVe.DaIn
        };
    }

    private static BusinessRuleException NotReplaceable(string message) => new(BusinessError.TicketNotReplaceable, message);
}
