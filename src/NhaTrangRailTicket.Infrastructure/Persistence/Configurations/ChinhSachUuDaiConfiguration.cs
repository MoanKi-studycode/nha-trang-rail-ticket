using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class ChinhSachUuDaiConfiguration : IEntityTypeConfiguration<ChinhSachUuDai>
{
    public void Configure(EntityTypeBuilder<ChinhSachUuDai> builder)
    {
        builder.ToTable("CHINHSACH_UUDAI", table =>
        {
            table.HasCheckConstraint("CK_CHINHSACH_UUDAI_TyLeGiamGia", "TyLeGiamGia BETWEEN 0 AND 100");
        });

        builder.HasKey(entity => entity.MaChinhSach).HasName("PK_CHINHSACH_UUDAI");

        builder.Property(entity => entity.MaChinhSach).HasMaxLength(20);
        builder.Property(entity => entity.TenDoiTuong).HasMaxLength(50);
        builder.Property(entity => entity.TyLeGiamGia).HasPrecision(5, 2);
        builder.Property(entity => entity.DieuKienApDung).HasMaxLength(100);
        builder.Property(entity => entity.TrangThaiApDung).HasMaxLength(20);
    }
}
