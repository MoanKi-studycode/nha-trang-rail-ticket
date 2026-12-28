using System.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.Services;

public class ShiftService(
    IAppDbContextFactory contextFactory,
    ICurrentEmployeeAccessor currentEmployee,
    IValidator<OpenShiftRequest> validator,
    TimeProvider timeProvider)
{
    public const int MaxListedShifts = 30;
    private static readonly TimeSpan SmallestStoredInterval = TimeSpan.FromSeconds(1);

    public async Task<string> OpenAsync(OpenShiftRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        validator.ValidateAndThrow(request);

        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await context.LockEmployeeAsync(employee.MaNhanVien, cancellationToken);
        var previousShifts = context.CaTruc.Where(shift => shift.MaNV_BanVe == employee.MaNhanVien);
        if (await previousShifts.AnyAsync(shift => shift.TrangThaiChotCa == TrangThaiChotCa.DangMo, cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.ShiftAlreadyOpen, "Bạn đang có một ca chưa chốt nên không mở thêm ca được.");
        }

        var lastEnd = await previousShifts.MaxAsync(shift => shift.GioKetThuc, cancellationToken);
        var openedShift = new CaTruc
        {
            MaCaTruc = RecordId.Create("CA"),
            MaNV_BanVe = employee.MaNhanVien,
            NgayTruc = timeProvider.GetVietnamToday(),
            TenCa = request.TenCa.Trim(),
            GioBatDau = FindStartAfter(lastEnd),
            TrangThaiChotCa = TrangThaiChotCa.DangMo
        };
        context.CaTruc.Add(openedShift);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return openedShift.MaCaTruc;
    }

    public async Task<ShiftReport?> GetCurrentAsync(CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var shiftId = await context.CaTruc
            .Where(shift => shift.MaNV_BanVe == employee.MaNhanVien && shift.TrangThaiChotCa == TrangThaiChotCa.DangMo)
            .Select(shift => shift.MaCaTruc)
            .FirstOrDefaultAsync(cancellationToken);

        return shiftId is null ? null : await CreateReportAsync(context, shiftId, cancellationToken);
    }

    public async Task<IReadOnlyList<ShiftSummary>> GetRecentAsync(CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe, VaiTro.KeToan);
        await using var context = await contextFactory.CreateAsync(cancellationToken);

        return await context.CaTruc
            .Where(shift => employee.VaiTro == VaiTro.KeToan || shift.MaNV_BanVe == employee.MaNhanVien)
            .OrderByDescending(shift => shift.TrangThaiChotCa == TrangThaiChotCa.DangMo)
            .ThenByDescending(shift => shift.GioBatDau)
            .ThenBy(shift => shift.MaCaTruc)
            .Take(MaxListedShifts)
            .Select(shift => new ShiftSummary(
                shift.MaCaTruc,
                shift.TenCa,
                shift.NgayTruc,
                shift.NhanVienBanVe.HoTenNV,
                shift.GioBatDau,
                shift.GioKetThuc,
                shift.TrangThaiChotCa))
            .ToListAsync(cancellationToken);
    }

    public async Task<ShiftReport> GetReportAsync(string shiftId, CancellationToken cancellationToken = default)
    {
        var employee = await currentEmployee.RequireRoleAsync(VaiTro.NhanVienBanVe, VaiTro.KeToan);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        var isVisible = await context.CaTruc.AnyAsync(
            shift => shift.MaCaTruc == shiftId && (employee.VaiTro == VaiTro.KeToan || shift.MaNV_BanVe == employee.MaNhanVien),
            cancellationToken);

        return isVisible
            ? await CreateReportAsync(context, shiftId, cancellationToken)
            : throw new BusinessRuleException(BusinessError.ShiftNotFound, "Không tìm thấy ca trực này.");
    }

    public async Task ReconcileAsync(string shiftId, IReadOnlyCollection<string> paymentIds, CancellationToken cancellationToken = default)
    {
        await currentEmployee.RequireRoleAsync(VaiTro.KeToan);
        var requestedIds = paymentIds.Distinct().ToArray();
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await context.LockShiftAsync(shiftId, cancellationToken);
        var payments = await context.GiaoDichThanhToan
            .Where(payment => payment.MaCaTruc == shiftId && requestedIds.Contains(payment.MaGiaoDich))
            .ToListAsync(cancellationToken);
        if (payments.Count != requestedIds.Length)
        {
            throw new BusinessRuleException(BusinessError.PaymentNotInShift, "Có giao dịch không thuộc ca này.");
        }

        foreach (var payment in payments)
        {
            payment.TrangThaiDoiSoat = TrangThaiDoiSoat.DaKhop;
        }

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<ShiftReport> CloseAsync(string shiftId, CancellationToken cancellationToken = default)
    {
        var accountant = await currentEmployee.RequireRoleAsync(VaiTro.KeToan);
        await using var context = await contextFactory.CreateAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var shift = await context.LockShiftAsync(shiftId, cancellationToken);
        await EnsureReadyToCloseAsync(context, shift, cancellationToken);
        var totals = await context.CalculateTotalsAsync(shift, cancellationToken);
        shift.TongTienMatThucThu = totals.TienMat;
        shift.TongTienChuyenKhoan = totals.ChuyenKhoan;
        shift.SoLuongVeHong = totals.SoLuongVeHong;
        shift.MaNV_KeToan = accountant.MaNhanVien;
        shift.GioKetThuc = timeProvider.GetUtcNowInSeconds();
        shift.TrangThaiChotCa = TrangThaiChotCa.DaChotBanGiao;

        await context.SaveChangesAsync(cancellationToken);
        var report = await CreateReportAsync(context, shiftId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return report;
    }

    private DateTime FindStartAfter(DateTime? lastEnd)
    {
        var now = timeProvider.GetUtcNowInSeconds();

        return lastEnd >= now ? lastEnd.Value.Add(SmallestStoredInterval) : now;
    }

    private static async Task EnsureReadyToCloseAsync(IAppDbContext context, CaTruc shift, CancellationToken cancellationToken)
    {
        if (await context.BienBanDoiTra.AnyAsync(
            record => record.MaNhanVien == shift.MaNV_BanVe && record.TrangThaiPheDuyet == TrangThaiPheDuyet.ChoDuyet,
            cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.PendingExchangeReturnsRemain, "Ca còn biên bản đổi/trả vé chờ duyệt.");
        }

        if (await context.VeTau.AnyAsync(
            ticket => ticket.MaNhanVien == shift.MaNV_BanVe && ticket.TrangThaiVe == TrangThaiVe.GiuTam,
            cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.HeldTicketsRemain, "Nhân viên bán vé còn vé giữ tạm chưa thanh toán.");
        }

        if (await context.GiaoDichThanhToan.AnyAsync(
            payment => payment.MaCaTruc == shift.MaCaTruc && payment.TrangThaiDoiSoat != TrangThaiDoiSoat.DaKhop,
            cancellationToken))
        {
            throw new BusinessRuleException(BusinessError.UnreconciledPaymentsRemain, "Ca còn giao dịch chưa đối soát.");
        }
    }

    private static async Task<ShiftReport> CreateReportAsync(IAppDbContext context, string shiftId, CancellationToken cancellationToken)
    {
        var shift = await context.CaTruc
            .AsNoTracking()
            .Include(candidate => candidate.NhanVienBanVe)
            .Include(candidate => candidate.NhanVienKeToan)
            .SingleAsync(candidate => candidate.MaCaTruc == shiftId, cancellationToken);
        var payments = await context.GiaoDichThanhToan
            .Where(payment => payment.MaCaTruc == shiftId)
            .OrderBy(payment => payment.ThoiGianGiaoDich)
            .ThenBy(payment => payment.MaGiaoDich)
            .Select(payment => new ShiftPayment(
                payment.MaGiaoDich,
                payment.PhuongThucTT,
                payment.SoTienThanhToan,
                payment.MaThamChieuNH,
                payment.ThoiGianGiaoDich,
                payment.TrangThaiDoiSoat))
            .ToListAsync(cancellationToken);

        return new ShiftReport(
            shift.MaCaTruc,
            shift.TenCa,
            shift.NgayTruc,
            shift.NhanVienBanVe.HoTenNV,
            shift.NhanVienKeToan?.HoTenNV,
            shift.GioBatDau,
            shift.GioKetThuc,
            shift.TrangThaiChotCa,
            await context.CalculateTotalsAsync(shift, cancellationToken),
            payments);
    }
}
