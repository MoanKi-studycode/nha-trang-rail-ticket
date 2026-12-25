using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class NhatKyHeThongConfiguration : IEntityTypeConfiguration<NhatKyHeThong>
{
    public void Configure(EntityTypeBuilder<NhatKyHeThong> builder)
    {
        builder.ToTable("NHATKY_HETHONG");

        builder.HasKey(entity => entity.Id).HasName("PK_NHATKY_HETHONG");

        builder.Property(entity => entity.Id).UseIdentityColumn();
        builder.Property(entity => entity.MaNhanVien).HasMaxLength(20);
        builder.Property(entity => entity.ThoiGian).HasDefaultValueSql("SYSUTCDATETIME()", "DF_NHATKY_ThoiGian");
        builder.Property(entity => entity.HanhDong).HasMaxLength(50);
        builder.Property(entity => entity.TenBang).HasMaxLength(50);
        builder.Property(entity => entity.KhoaBanGhi).HasMaxLength(50);

        builder.HasOne(entity => entity.NhanVien)
            .WithMany()
            .HasForeignKey(entity => entity.MaNhanVien)
            .HasConstraintName("FK_NHATKY_NHANVIEN");
    }
}
