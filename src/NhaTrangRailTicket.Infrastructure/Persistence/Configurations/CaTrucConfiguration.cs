using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class CaTrucConfiguration : IEntityTypeConfiguration<CaTruc>
{
    public void Configure(EntityTypeBuilder<CaTruc> builder)
    {
        builder.ToTable("CATRUC", table =>
        {
            table.HasCheckConstraint("CK_CATRUC_TienMat", "TongTienMatThucThu >= 0");
            table.HasCheckConstraint("CK_CATRUC_ChuyenKhoan", "TongTienChuyenKhoan >= 0");
            table.HasCheckConstraint("CK_CATRUC_VeHong", "SoLuongVeHong >= 0");
            table.HasCheckConstraint("CK_CATRUC_TrangThai", DatabaseValues.InClause("TrangThaiChotCa", DatabaseValues.TrangThaiChotCa.Values));
        });

        builder.HasKey(entity => entity.MaCaTruc).HasName("PK_CATRUC");

        builder.Property(entity => entity.MaCaTruc).HasMaxLength(20);
        builder.Property(entity => entity.MaNV_BanVe).HasMaxLength(20);
        builder.Property(entity => entity.MaNV_KeToan).HasMaxLength(20);
        builder.Property(entity => entity.TenCa).HasMaxLength(30);
        builder.Property(entity => entity.TongTienMatThucThu).HasDefaultValueSql("0", "DF_CATRUC_TienMat");
        builder.Property(entity => entity.TongTienChuyenKhoan).HasDefaultValueSql("0", "DF_CATRUC_ChuyenKhoan");
        builder.Property(entity => entity.SoLuongVeHong).HasDefaultValueSql("0", "DF_CATRUC_VeHong");
        builder.Property(entity => entity.TrangThaiChotCa).HasConversion(new EnumTextConverter<TrangThaiChotCa>(DatabaseValues.TrangThaiChotCa)).HasMaxLength(30);

        builder.HasOne(entity => entity.NhanVienBanVe)
            .WithMany()
            .HasForeignKey(entity => entity.MaNV_BanVe)
            .HasConstraintName("FK_CATRUC_NV_BanVe");
        builder.HasOne(entity => entity.NhanVienKeToan)
            .WithMany()
            .HasForeignKey(entity => entity.MaNV_KeToan)
            .HasConstraintName("FK_CATRUC_NV_KeToan");
    }
}
