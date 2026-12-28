using System.Data;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Services;

public class TicketIssuingService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    PassengerService passengerService,
    IActiveSeatConflictDetector seatConflictDetector,
    TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<IssuedTicket>> IssueAsync(
        IReadOnlyCollection<TicketRequest> requests,
        CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        if (requests.Count == 0 || requests.DistinctBy(request => request.MaCho).Count() != requests.Count)
        {
            throw new ArgumentException("Phải có ít nhất một vé và mỗi chỗ chỉ lập một vé.", nameof(requests));
        }

        var passengers = requests.ToDictionary(request => request.MaCho, request => passengerService.CreatePassenger(request.HanhKhach));

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var seats = await context.LockSeatsAsync(requests.Select(request => request.MaCho), cancellationToken);
        var now = timeProvider.GetUtcNowInSeconds();
        foreach (var request in requests)
        {
            EnsureHoldIsStillOwned(seats.GetValueOrDefault(request.MaCho), request, now);
        }

        var tripIds = await FindTripIdsAsync(context, seats.Values, cancellationToken);
        var policies = await FindPoliciesAsync(context, requests, cancellationToken);
        var bookingId = RecordId.Create("DC");
        var tickets = requests
            .Select(request => CreateTicket(
                seats[request.MaCho],
                tripIds[seats[request.MaCho].MaToa],
                policies[request.MaChinhSach],
                passengers[request.MaCho],
                employee.MaNhanVien,
                bookingId,
                now))
            .ToList();
        await context.EnsureTicketsCanBeSoldAsync(tickets, now, cancellationToken);
        context.VeTau.AddRange(tickets);

        await SaveTicketsAsync(context, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return [.. tickets.Select(ticket => new IssuedTicket(
            ticket.MaVe,
            ticket.MaDatCho,
            ticket.MaCho,
            new TicketPrice(ticket.GiaVeGoc, ticket.TienGiamGia, ticket.ThanhTien),
            seats[ticket.MaCho].GiuTamHetHan!.Value))];
    }

    private static void EnsureHoldIsStillOwned(ChoNgoi? seat, TicketRequest request, DateTime now)
    {
        if (seat is null || !QuyTacChoNgoi.DangDuocGiu(seat, now) || !seat.RowVersion.SequenceEqual(request.RowVersion))
        {
            throw new BusinessRuleException(BusinessError.SeatHoldLost, $"Chỗ {request.MaCho} không còn được giữ, hãy giữ chỗ lại.");
        }
    }

    private static Task<Dictionary<string, string>> FindTripIdsAsync(
        IAppDbContext context,
        IEnumerable<ChoNgoi> seats,
        CancellationToken cancellationToken)
    {
        var carriageIds = seats.Select(seat => seat.MaToa).Distinct().ToArray();

        return context.ToaXe
            .Where(carriage => carriageIds.Contains(carriage.MaToa))
            .ToDictionaryAsync(carriage => carriage.MaToa, carriage => carriage.MaChuyenTau, cancellationToken);
    }

    private static async Task<Dictionary<string, ChinhSachUuDai>> FindPoliciesAsync(
        IAppDbContext context,
        IEnumerable<TicketRequest> requests,
        CancellationToken cancellationToken)
    {
        var policyIds = requests.Select(request => request.MaChinhSach).Distinct().ToArray();
        var policies = await context.ChinhSachUuDai
            .Where(policy => policyIds.Contains(policy.MaChinhSach))
            .ToDictionaryAsync(policy => policy.MaChinhSach, cancellationToken);
        var missingId = policyIds.FirstOrDefault(policyId => !policies.ContainsKey(policyId));

        return missingId is null
            ? policies
            : throw new BusinessRuleException(BusinessError.DiscountPolicyNotActive, $"Không có ưu đãi {missingId}.");
    }

    private static VeTau CreateTicket(
        ChoNgoi seat,
        string tripId,
        ChinhSachUuDai policy,
        HanhKhach passenger,
        string employeeId,
        string bookingId,
        DateTime now)
    {
        var ticketId = RecordId.Create("VE");
        var price = PricingService.Calculate(seat, policy);

        return new VeTau
        {
            MaVe = ticketId,
            MaChinhSach = policy.MaChinhSach,
            MaCho = seat.MaCho,
            MaChuyenTau = tripId,
            MaHanhKhach = passenger.MaHanhKhach,
            HanhKhach = passenger,
            MaNhanVien = employeeId,
            MaDatCho = bookingId,
            ChuoiQRCode = TicketQrCode.Create(ticketId, tripId, seat.MaCho),
            GiaVeGoc = price.GiaVeGoc,
            TienGiamGia = price.TienGiamGia,
            ThanhTien = price.ThanhTien,
            NgayGioLap = now,
            TrangThaiVe = TrangThaiVe.GiuTam
        };
    }

    private async Task SaveTicketsAsync(IAppDbContext context, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (seatConflictDetector.IsActiveSeatConflict(exception))
        {
            throw new BusinessRuleException(BusinessError.SeatAlreadyTicketed, "Có chỗ đã được lập vé trước đó.", exception);
        }
    }
}
