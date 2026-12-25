using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class ChuyenTauConfiguration : IEntityTypeConfiguration<ChuyenTau>
{
    public void Configure(EntityTypeBuilder<ChuyenTau> builder)
    {
        builder.ToTable("CHUYENTAU");

        builder.HasKey(entity => entity.MaChuyenTau).HasName("PK_CHUYENTAU");

        builder.Property(entity => entity.MaChuyenTau).HasMaxLength(20);
        builder.Property(entity => entity.MacTau).HasMaxLength(10);
        builder.Property(entity => entity.GaDi).HasMaxLength(50);
        builder.Property(entity => entity.GaDen).HasMaxLength(50);
        builder.Property(entity => entity.TrangThaiChuyen).HasMaxLength(30);
    }
}
