using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class ChoNgoiConfiguration : IEntityTypeConfiguration<ChoNgoi>
{
    public void Configure(EntityTypeBuilder<ChoNgoi> builder)
    {
        builder.ToTable("CHONGOI", table =>
        {
            table.HasCheckConstraint("CK_CHONGOI_SoCho", "SoCho > 0");
            table.HasCheckConstraint("CK_CHONGOI_DonGiaGoc", "DonGiaGoc >= 0");
            table.HasCheckConstraint("CK_CHONGOI_TrangThaiCho", DatabaseValues.InClause("TrangThaiCho", DatabaseValues.TrangThaiCho.Values));
        });

        builder.HasKey(entity => entity.MaCho).HasName("PK_CHONGOI");
        builder.HasAlternateKey(entity => new { entity.MaToa, entity.SoCho }).HasName("UQ_CHONGOI_Toa_SoCho");

        builder.Property(entity => entity.MaCho).HasMaxLength(20);
        builder.Property(entity => entity.MaToa).HasMaxLength(20);
        builder.Property(entity => entity.ViTriTang).HasMaxLength(20);
        builder.Property(entity => entity.TrangThaiCho).HasConversion(new EnumTextConverter<TrangThaiCho>(DatabaseValues.TrangThaiCho)).HasMaxLength(30);
        builder.Property(entity => entity.RowVersion).IsRowVersion();

        builder.HasOne(entity => entity.ToaXe)
            .WithMany(parent => parent.DanhSachChoNgoi)
            .HasForeignKey(entity => entity.MaToa)
            .HasConstraintName("FK_CHONGOI_TOAXE");
    }
}
