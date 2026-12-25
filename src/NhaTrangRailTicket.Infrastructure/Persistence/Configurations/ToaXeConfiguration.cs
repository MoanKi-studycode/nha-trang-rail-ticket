using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class ToaXeConfiguration : IEntityTypeConfiguration<ToaXe>
{
    public void Configure(EntityTypeBuilder<ToaXe> builder)
    {
        builder.ToTable("TOAXE", table =>
        {
            table.HasCheckConstraint("CK_TOAXE_SoToa", "SoToa > 0");
            table.HasCheckConstraint("CK_TOAXE_SoLuongCho", "SoLuongCho > 0");
        });

        builder.HasKey(entity => entity.MaToa).HasName("PK_TOAXE");
        builder.HasAlternateKey(entity => new { entity.MaChuyenTau, entity.SoToa }).HasName("UQ_TOAXE_Chuyen_SoToa");

        builder.Property(entity => entity.MaToa).HasMaxLength(20);
        builder.Property(entity => entity.MaChuyenTau).HasMaxLength(20);
        builder.Property(entity => entity.LoaiToa).HasMaxLength(50);

        builder.HasOne(entity => entity.ChuyenTau)
            .WithMany(parent => parent.DanhSachToaXe)
            .HasForeignKey(entity => entity.MaChuyenTau)
            .HasConstraintName("FK_TOAXE_CHUYENTAU");
    }
}
