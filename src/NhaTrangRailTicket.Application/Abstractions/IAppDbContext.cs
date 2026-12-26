using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Abstractions;

public interface IAppDbContext : IAsyncDisposable
{
    DbSet<ChuyenTau> ChuyenTau { get; }

    DbSet<ToaXe> ToaXe { get; }

    DbSet<ChoNgoi> ChoNgoi { get; }

    DbSet<ChinhSachUuDai> ChinhSachUuDai { get; }

    DbSet<HanhKhach> HanhKhach { get; }

    DbSet<NhanVien> NhanVien { get; }

    DbSet<CaTruc> CaTruc { get; }

    DbSet<GiaoDichThanhToan> GiaoDichThanhToan { get; }

    DbSet<VeTau> VeTau { get; }

    DbSet<BienBanDoiTra> BienBanDoiTra { get; }

    DbSet<NhatKyHeThong> NhatKyHeThong { get; }

    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
