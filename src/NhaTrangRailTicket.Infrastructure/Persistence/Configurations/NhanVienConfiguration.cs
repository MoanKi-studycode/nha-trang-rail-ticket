using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class NhanVienConfiguration : IEntityTypeConfiguration<NhanVien>
{
    public void Configure(EntityTypeBuilder<NhanVien> builder)
    {
        builder.ToTable("NHANVIEN", table =>
        {
            table.HasCheckConstraint("CK_NHANVIEN_VaiTro", DatabaseValues.InClause("VaiTro", DatabaseValues.VaiTro.Values));
            table.HasCheckConstraint("CK_NHANVIEN_SoLanSai", "SoLanSaiMatKhau >= 0");
        });

        builder.HasKey(entity => entity.MaNhanVien).HasName("PK_NHANVIEN");
        builder.HasAlternateKey(entity => entity.TenDangNhap).HasName("UQ_NHANVIEN_TenDangNhap");

        builder.Property(entity => entity.MaNhanVien).HasMaxLength(20);
        builder.Property(entity => entity.HoTenNV).HasMaxLength(100);
        builder.Property(entity => entity.VaiTro).HasConversion(new EnumTextConverter<VaiTro>(DatabaseValues.VaiTro)).HasMaxLength(30);
        builder.Property(entity => entity.CuaSoLamViec).HasMaxLength(20);
        builder.Property(entity => entity.TrangThaiLamViec).HasMaxLength(20);
        builder.Property(entity => entity.TenDangNhap).HasMaxLength(50);
        builder.Property(entity => entity.MatKhauHash).HasMaxLength(255);
        builder.Property(entity => entity.SoLanSaiMatKhau).HasDefaultValueSql("0", "DF_NHANVIEN_SoLanSai");
    }
}
