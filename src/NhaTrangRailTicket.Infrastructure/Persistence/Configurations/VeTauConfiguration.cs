using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class VeTauConfiguration : IEntityTypeConfiguration<VeTau>
{
    public void Configure(EntityTypeBuilder<VeTau> builder)
    {
        builder.ToTable("VETAU", table =>
        {
            table.HasCheckConstraint("CK_VETAU_GiaVeGoc", "GiaVeGoc >= 0");
            table.HasCheckConstraint("CK_VETAU_TienGiamGia", "TienGiamGia >= 0");
            table.HasCheckConstraint("CK_VETAU_ThanhTien", "ThanhTien >= 0 AND ThanhTien = GiaVeGoc - TienGiamGia");
            table.HasCheckConstraint("CK_VETAU_TrangThai", DatabaseValues.InClause("TrangThaiVe", DatabaseValues.TrangThaiVe.Values));
        });

        builder.HasKey(entity => entity.MaVe).HasName("PK_VETAU");

        builder.Property(entity => entity.MaVe).HasMaxLength(20);
        builder.Property(entity => entity.MaChinhSach).HasMaxLength(20);
        builder.Property(entity => entity.MaCho).HasMaxLength(20);
        builder.Property(entity => entity.MaChuyenTau).HasMaxLength(20);
        builder.Property(entity => entity.MaHanhKhach).HasMaxLength(20);
        builder.Property(entity => entity.MaGiaoDich).HasMaxLength(20);
        builder.Property(entity => entity.MaNhanVien).HasMaxLength(20);
        builder.Property(entity => entity.MaDatCho).HasMaxLength(20);
        builder.Property(entity => entity.MaTraCuuHoaDon).HasMaxLength(30);
        builder.Property(entity => entity.ChuoiQRCode).HasMaxLength(255);
        builder.Property(entity => entity.TrangThaiVe).HasConversion(new EnumTextConverter<TrangThaiVe>(DatabaseValues.TrangThaiVe)).HasMaxLength(30);

        builder.HasOne(entity => entity.ChinhSachUuDai)
            .WithMany()
            .HasForeignKey(entity => entity.MaChinhSach)
            .HasConstraintName("FK_VETAU_CHINHSACH");
        builder.HasOne(entity => entity.ChoNgoi)
            .WithMany()
            .HasForeignKey(entity => entity.MaCho)
            .HasConstraintName("FK_VETAU_CHONGOI");
        builder.HasOne(entity => entity.ChuyenTau)
            .WithMany()
            .HasForeignKey(entity => entity.MaChuyenTau)
            .HasConstraintName("FK_VETAU_CHUYENTAU");
        builder.HasOne(entity => entity.HanhKhach)
            .WithMany()
            .HasForeignKey(entity => entity.MaHanhKhach)
            .HasConstraintName("FK_VETAU_HANHKHACH");
        builder.HasOne(entity => entity.GiaoDichThanhToan)
            .WithMany(parent => parent.DanhSachVeTau)
            .HasForeignKey(entity => entity.MaGiaoDich)
            .HasConstraintName("FK_VETAU_GIAODICH");
        builder.HasOne(entity => entity.NhanVien)
            .WithMany()
            .HasForeignKey(entity => entity.MaNhanVien)
            .HasConstraintName("FK_VETAU_NHANVIEN");

        builder.HasIndex(entity => new { entity.MaChuyenTau, entity.MaCho })
            .IsUnique()
            .HasDatabaseName(DatabaseIndexNames.ActiveSeat)
            .HasFilter(DatabaseValues.InClause(
                nameof(VeTau.TrangThaiVe),
                [DatabaseValues.TrangThaiVe[TrangThaiVe.GiuTam], DatabaseValues.TrangThaiVe[TrangThaiVe.DaIn]]));
    }
}
