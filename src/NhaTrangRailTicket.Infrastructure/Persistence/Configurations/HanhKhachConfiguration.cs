using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Infrastructure.Persistence.Configurations;

internal sealed class HanhKhachConfiguration : IEntityTypeConfiguration<HanhKhach>
{
    public void Configure(EntityTypeBuilder<HanhKhach> builder)
    {
        builder.ToTable("HANHKHACH");

        builder.HasKey(entity => entity.MaHanhKhach).HasName("PK_HANHKHACH");

        builder.Property(entity => entity.MaHanhKhach).HasMaxLength(20);
        builder.Property(entity => entity.HoTen).HasMaxLength(100);
        builder.Property(entity => entity.LoaiGiayTo).HasMaxLength(30);
        builder.Property(entity => entity.SoGiayTo_NgaySinh).HasMaxLength(30);
        builder.Property(entity => entity.SoDienThoai).HasMaxLength(15);
    }
}
