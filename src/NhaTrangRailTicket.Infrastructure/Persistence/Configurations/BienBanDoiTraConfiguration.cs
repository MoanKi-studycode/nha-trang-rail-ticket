using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class BienBanDoiTraConfiguration : IEntityTypeConfiguration<BienBanDoiTra>
{
    public void Configure(EntityTypeBuilder<BienBanDoiTra> builder)
    {
        builder.ToTable("BIENBAN_DOITRA", table =>
        {
            table.HasCheckConstraint("CK_BIENBAN_LoaiYeuCau", DatabaseValues.InClause("LoaiYeuCau", DatabaseValues.LoaiYeuCau.Values));
            table.HasCheckConstraint("CK_BIENBAN_TyLeKhauTru", "TyLeKhauTru BETWEEN 0 AND 100");
            table.HasCheckConstraint("CK_BIENBAN_SoTienKhauTru", "SoTienKhauTru >= 0");
            table.HasCheckConstraint("CK_BIENBAN_SoTienHoanTra", "SoTienHoanTra >= 0");
            table.HasCheckConstraint("CK_BIENBAN_TrangThai", DatabaseValues.InClause("TrangThaiPheDuyet", DatabaseValues.TrangThaiPheDuyet.Values));
        });

        builder.HasKey(entity => entity.MaBienBan).HasName("PK_BIENBAN_DOITRA");
        builder.HasAlternateKey(entity => entity.MaVe).HasName("UQ_BIENBAN_MaVe");

        builder.Property(entity => entity.MaBienBan).HasMaxLength(20);
        builder.Property(entity => entity.MaNhanVien).HasMaxLength(20);
        builder.Property(entity => entity.MaVe).HasMaxLength(20);
        builder.Property(entity => entity.MaVeMoi).HasMaxLength(20);
        builder.Property(entity => entity.LoaiYeuCau).HasConversion(new EnumTextConverter<LoaiYeuCau>(DatabaseValues.LoaiYeuCau)).HasMaxLength(20);
        builder.Property(entity => entity.LyDo).HasMaxLength(200);
        builder.Property(entity => entity.TyLeKhauTru).HasPrecision(5, 2);
        builder.Property(entity => entity.TrangThaiPheDuyet).HasConversion(new EnumTextConverter<TrangThaiPheDuyet>(DatabaseValues.TrangThaiPheDuyet)).HasMaxLength(30);

        builder.HasOne(entity => entity.NhanVien)
            .WithMany()
            .HasForeignKey(entity => entity.MaNhanVien)
            .HasConstraintName("FK_BIENBAN_NHANVIEN");
        builder.HasOne(entity => entity.VeTau)
            .WithMany()
            .HasForeignKey(entity => entity.MaVe)
            .HasConstraintName("FK_BIENBAN_VE_CU");
        builder.HasOne(entity => entity.VeTauMoi)
            .WithMany()
            .HasForeignKey(entity => entity.MaVeMoi)
            .HasConstraintName("FK_BIENBAN_VE_MOI");
    }
}
