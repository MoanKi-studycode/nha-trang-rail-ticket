using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class GiaoDichThanhToanConfiguration : IEntityTypeConfiguration<GiaoDichThanhToan>
{
    public void Configure(EntityTypeBuilder<GiaoDichThanhToan> builder)
    {
        builder.ToTable("GIAODICH_TT", table =>
        {
            table.HasCheckConstraint("CK_GIAODICH_TT_SoTien", "SoTienThanhToan > 0");
            table.HasCheckConstraint("CK_GIAODICH_TT_PhuongThuc", DatabaseValues.InClause("PhuongThucTT", DatabaseValues.PhuongThucTT.Values));
            table.HasCheckConstraint("CK_GIAODICH_TT_DoiSoat", DatabaseValues.InClause("TrangThaiDoiSoat", DatabaseValues.TrangThaiDoiSoat.Values));
        });

        builder.HasKey(entity => entity.MaGiaoDich).HasName("PK_GIAODICH_TT");

        builder.Property(entity => entity.MaGiaoDich).HasMaxLength(20);
        builder.Property(entity => entity.MaCaTruc).HasMaxLength(20);
        builder.Property(entity => entity.PhuongThucTT).HasConversion(new EnumTextConverter<PhuongThucTT>(DatabaseValues.PhuongThucTT)).HasMaxLength(30);
        builder.Property(entity => entity.MaThamChieuNH).HasMaxLength(50);
        builder.Property(entity => entity.TrangThaiDoiSoat).HasConversion(new EnumTextConverter<TrangThaiDoiSoat>(DatabaseValues.TrangThaiDoiSoat)).HasMaxLength(30);

        builder.HasOne(entity => entity.CaTruc)
            .WithMany(parent => parent.DanhSachGiaoDich)
            .HasForeignKey(entity => entity.MaCaTruc)
            .HasConstraintName("FK_GIAODICH_TT_CATRUC");
    }
}
