using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<ChuyenTau> ChuyenTau => Set<ChuyenTau>();

    public DbSet<ToaXe> ToaXe => Set<ToaXe>();

    public DbSet<ChoNgoi> ChoNgoi => Set<ChoNgoi>();

    public DbSet<ChinhSachUuDai> ChinhSachUuDai => Set<ChinhSachUuDai>();

    public DbSet<HanhKhach> HanhKhach => Set<HanhKhach>();

    public DbSet<NhanVien> NhanVien => Set<NhanVien>();

    public DbSet<CaTruc> CaTruc => Set<CaTruc>();

    public DbSet<GiaoDichThanhToan> GiaoDichThanhToan => Set<GiaoDichThanhToan>();

    public DbSet<VeTau> VeTau => Set<VeTau>();

    public DbSet<BienBanDoiTra> BienBanDoiTra => Set<BienBanDoiTra>();

    public DbSet<NhatKyHeThong> NhatKyHeThong => Set<NhatKyHeThong>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Remove<ForeignKeyIndexConvention>();
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>().HaveColumnType("datetime2(0)");
        configurationBuilder.Properties<TimeOnly>().HaveColumnType("time(0)");
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
        }
    }
}
