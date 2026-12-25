using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NhaTrangRailTicket.Infrastructure.Persistence;

#nullable disable

namespace NhaTrangRailTicket.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261225150400_InitialCreate")]
    partial class InitialCreate
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.16")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.BienBanDoiTra", b =>
                {
                    b.Property<string>("MaBienBan")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("LoaiYeuCau")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("LyDo")
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<string>("MaNhanVien")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaVe")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaVeMoi")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<decimal>("SoTienHoanTra")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<decimal>("SoTienKhauTru")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateTime>("ThoiGianYeuCau")
                        .HasColumnType("datetime2(0)");

                    b.Property<string>("TrangThaiPheDuyet")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<decimal>("TyLeKhauTru")
                        .HasPrecision(5, 2)
                        .HasColumnType("decimal(5,2)");

                    b.HasKey("MaBienBan")
                        .HasName("PK_BIENBAN_DOITRA");

                    b.HasAlternateKey("MaVe")
                        .HasName("UQ_BIENBAN_MaVe");

                    b.ToTable("BIENBAN_DOITRA", null, t =>
                        {
                            t.HasCheckConstraint("CK_BIENBAN_LoaiYeuCau", "LoaiYeuCau IN (N'Đổi vé', N'Trả vé')");

                            t.HasCheckConstraint("CK_BIENBAN_SoTienHoanTra", "SoTienHoanTra >= 0");

                            t.HasCheckConstraint("CK_BIENBAN_SoTienKhauTru", "SoTienKhauTru >= 0");

                            t.HasCheckConstraint("CK_BIENBAN_TrangThai", "TrangThaiPheDuyet IN (N'Chờ duyệt', N'Đã hoàn tiền', N'Đã đổi vé')");

                            t.HasCheckConstraint("CK_BIENBAN_TyLeKhauTru", "TyLeKhauTru BETWEEN 0 AND 100");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.CaTruc", b =>
                {
                    b.Property<string>("MaCaTruc")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateTime>("GioBatDau")
                        .HasColumnType("datetime2(0)");

                    b.Property<DateTime?>("GioKetThuc")
                        .HasColumnType("datetime2(0)");

                    b.Property<string>("MaNV_BanVe")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaNV_KeToan")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateOnly>("NgayTruc")
                        .HasColumnType("date");

                    b.Property<int>("SoLuongVeHong")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValueSql("0", "DF_CATRUC_VeHong");

                    b.Property<string>("TenCa")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<decimal>("TongTienChuyenKhoan")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)")
                        .HasDefaultValueSql("0", "DF_CATRUC_ChuyenKhoan");

                    b.Property<decimal>("TongTienMatThucThu")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)")
                        .HasDefaultValueSql("0", "DF_CATRUC_TienMat");

                    b.Property<string>("TrangThaiChotCa")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("MaCaTruc")
                        .HasName("PK_CATRUC");

                    b.ToTable("CATRUC", null, t =>
                        {
                            t.HasCheckConstraint("CK_CATRUC_ChuyenKhoan", "TongTienChuyenKhoan >= 0");

                            t.HasCheckConstraint("CK_CATRUC_TienMat", "TongTienMatThucThu >= 0");

                            t.HasCheckConstraint("CK_CATRUC_TrangThai", "TrangThaiChotCa IN (N'Đang mở', N'Đã chốt bàn giao')");

                            t.HasCheckConstraint("CK_CATRUC_VeHong", "SoLuongVeHong >= 0");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ChinhSachUuDai", b =>
                {
                    b.Property<string>("MaChinhSach")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("DieuKienApDung")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("TenDoiTuong")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("TrangThaiApDung")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<decimal>("TyLeGiamGia")
                        .HasPrecision(5, 2)
                        .HasColumnType("decimal(5,2)");

                    b.HasKey("MaChinhSach")
                        .HasName("PK_CHINHSACH_UUDAI");

                    b.ToTable("CHINHSACH_UUDAI", null, t =>
                        {
                            t.HasCheckConstraint("CK_CHINHSACH_UUDAI_TyLeGiamGia", "TyLeGiamGia BETWEEN 0 AND 100");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ChoNgoi", b =>
                {
                    b.Property<string>("MaCho")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<decimal>("DonGiaGoc")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateTime?>("GiuTamHetHan")
                        .HasColumnType("datetime2(0)");

                    b.Property<string>("MaToa")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("SoCho")
                        .HasColumnType("int");

                    b.Property<string>("TrangThaiCho")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("ViTriTang")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.HasKey("MaCho")
                        .HasName("PK_CHONGOI");

                    b.HasAlternateKey("MaToa", "SoCho")
                        .HasName("UQ_CHONGOI_Toa_SoCho");

                    b.ToTable("CHONGOI", null, t =>
                        {
                            t.HasCheckConstraint("CK_CHONGOI_DonGiaGoc", "DonGiaGoc >= 0");

                            t.HasCheckConstraint("CK_CHONGOI_SoCho", "SoCho > 0");

                            t.HasCheckConstraint("CK_CHONGOI_TrangThaiCho", "TrangThaiCho IN (N'Trống', N'Giữ tạm', N'Đã bán')");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ChuyenTau", b =>
                {
                    b.Property<string>("MaChuyenTau")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("GaDen")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("GaDi")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<TimeOnly>("GioXuatPhat")
                        .HasColumnType("time(0)");

                    b.Property<string>("MacTau")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<DateOnly>("NgayKhoiHanh")
                        .HasColumnType("date");

                    b.Property<string>("TrangThaiChuyen")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("MaChuyenTau")
                        .HasName("PK_CHUYENTAU");

                    b.ToTable("CHUYENTAU", (string)null);
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.GiaoDichThanhToan", b =>
                {
                    b.Property<string>("MaGiaoDich")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaCaTruc")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaThamChieuNH")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("PhuongThucTT")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<decimal>("SoTienThanhToan")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateTime>("ThoiGianGiaoDich")
                        .HasColumnType("datetime2(0)");

                    b.Property<string>("TrangThaiDoiSoat")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("MaGiaoDich")
                        .HasName("PK_GIAODICH_TT");

                    b.ToTable("GIAODICH_TT", null, t =>
                        {
                            t.HasCheckConstraint("CK_GIAODICH_TT_DoiSoat", "TrangThaiDoiSoat IN (N'Chưa đối soát', N'Đã khớp')");

                            t.HasCheckConstraint("CK_GIAODICH_TT_PhuongThuc", "PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản QR', N'POS')");

                            t.HasCheckConstraint("CK_GIAODICH_TT_SoTien", "SoTienThanhToan > 0");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.HanhKhach", b =>
                {
                    b.Property<string>("MaHanhKhach")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("HoTen")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("LoaiGiayTo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("SoDienThoai")
                        .HasMaxLength(15)
                        .HasColumnType("nvarchar(15)");

                    b.Property<string>("SoGiayTo_NgaySinh")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("MaHanhKhach")
                        .HasName("PK_HANHKHACH");

                    b.ToTable("HANHKHACH", (string)null);
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.NhanVien", b =>
                {
                    b.Property<string>("MaNhanVien")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateTime?>("BiKhoaDen")
                        .HasColumnType("datetime2(0)");

                    b.Property<string>("CuaSoLamViec")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("HoTenNV")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("MatKhauHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<int>("SoLanSaiMatKhau")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValueSql("0", "DF_NHANVIEN_SoLanSai");

                    b.Property<string>("TenDangNhap")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("TrangThaiLamViec")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("VaiTro")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("MaNhanVien")
                        .HasName("PK_NHANVIEN");

                    b.HasAlternateKey("TenDangNhap")
                        .HasName("UQ_NHANVIEN_TenDangNhap");

                    b.ToTable("NHANVIEN", null, t =>
                        {
                            t.HasCheckConstraint("CK_NHANVIEN_SoLanSai", "SoLanSaiMatKhau >= 0");

                            t.HasCheckConstraint("CK_NHANVIEN_VaiTro", "VaiTro IN (N'NV bán vé', N'Kế toán', N'Trực ban')");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.NhatKyHeThong", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<long>("Id"));

                    b.Property<string>("DuLieuCu")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("DuLieuMoi")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("HanhDong")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("KhoaBanGhi")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("MaNhanVien")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("TenBang")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTime>("ThoiGian")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("datetime2(0)")
                        .HasDefaultValueSql("SYSUTCDATETIME()", "DF_NHATKY_ThoiGian");

                    b.HasKey("Id")
                        .HasName("PK_NHATKY_HETHONG");

                    b.ToTable("NHATKY_HETHONG", (string)null);
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ToaXe", b =>
                {
                    b.Property<string>("MaToa")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("LoaiToa")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("MaChuyenTau")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<int>("SoLuongCho")
                        .HasColumnType("int");

                    b.Property<int>("SoToa")
                        .HasColumnType("int");

                    b.HasKey("MaToa")
                        .HasName("PK_TOAXE");

                    b.HasAlternateKey("MaChuyenTau", "SoToa")
                        .HasName("UQ_TOAXE_Chuyen_SoToa");

                    b.ToTable("TOAXE", null, t =>
                        {
                            t.HasCheckConstraint("CK_TOAXE_SoLuongCho", "SoLuongCho > 0");

                            t.HasCheckConstraint("CK_TOAXE_SoToa", "SoToa > 0");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.VeTau", b =>
                {
                    b.Property<string>("MaVe")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("ChuoiQRCode")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<decimal>("GiaVeGoc")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("MaChinhSach")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaCho")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaChuyenTau")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaDatCho")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaGiaoDich")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaHanhKhach")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaNhanVien")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("MaTraCuuHoaDon")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateTime>("NgayGioLap")
                        .HasColumnType("datetime2(0)");

                    b.Property<decimal>("ThanhTien")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<decimal>("TienGiamGia")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("TrangThaiVe")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("MaVe")
                        .HasName("PK_VETAU");

                    b.HasIndex("MaChuyenTau", "MaCho")
                        .IsUnique()
                        .HasDatabaseName("UX_VETAU_ActiveSeat")
                        .HasFilter("TrangThaiVe IN (N'Giữ tạm', N'Đã in')");

                    b.ToTable("VETAU", null, t =>
                        {
                            t.HasCheckConstraint("CK_VETAU_GiaVeGoc", "GiaVeGoc >= 0");

                            t.HasCheckConstraint("CK_VETAU_ThanhTien", "ThanhTien >= 0 AND ThanhTien = GiaVeGoc - TienGiamGia");

                            t.HasCheckConstraint("CK_VETAU_TienGiamGia", "TienGiamGia >= 0");

                            t.HasCheckConstraint("CK_VETAU_TrangThai", "TrangThaiVe IN (N'Giữ tạm', N'Đã in', N'Phôi hỏng', N'Đã hủy')");
                        });
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.BienBanDoiTra", b =>
                {
                    b.HasOne("NhaTrangRailTicket.Domain.Entities.NhanVien", "NhanVien")
                        .WithMany()
                        .HasForeignKey("MaNhanVien")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_BIENBAN_NHANVIEN");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.VeTau", "VeTau")
                        .WithMany()
                        .HasForeignKey("MaVe")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_BIENBAN_VE_CU");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.VeTau", "VeTauMoi")
                        .WithMany()
                        .HasForeignKey("MaVeMoi")
                        .OnDelete(DeleteBehavior.NoAction)
                        .HasConstraintName("FK_BIENBAN_VE_MOI");

                    b.Navigation("NhanVien");

                    b.Navigation("VeTau");

                    b.Navigation("VeTauMoi");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.CaTruc", b =>
                {
                    b.HasOne("NhaTrangRailTicket.Domain.Entities.NhanVien", "NhanVienBanVe")
                        .WithMany()
                        .HasForeignKey("MaNV_BanVe")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_CATRUC_NV_BanVe");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.NhanVien", "NhanVienKeToan")
                        .WithMany()
                        .HasForeignKey("MaNV_KeToan")
                        .OnDelete(DeleteBehavior.NoAction)
                        .HasConstraintName("FK_CATRUC_NV_KeToan");

                    b.Navigation("NhanVienBanVe");

                    b.Navigation("NhanVienKeToan");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ChoNgoi", b =>
                {
                    b.HasOne("NhaTrangRailTicket.Domain.Entities.ToaXe", "ToaXe")
                        .WithMany("DanhSachChoNgoi")
                        .HasForeignKey("MaToa")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_CHONGOI_TOAXE");

                    b.Navigation("ToaXe");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.GiaoDichThanhToan", b =>
                {
                    b.HasOne("NhaTrangRailTicket.Domain.Entities.CaTruc", "CaTruc")
                        .WithMany("DanhSachGiaoDich")
                        .HasForeignKey("MaCaTruc")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_GIAODICH_TT_CATRUC");

                    b.Navigation("CaTruc");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.NhatKyHeThong", b =>
                {
                    b.HasOne("NhaTrangRailTicket.Domain.Entities.NhanVien", "NhanVien")
                        .WithMany()
                        .HasForeignKey("MaNhanVien")
                        .OnDelete(DeleteBehavior.NoAction)
                        .HasConstraintName("FK_NHATKY_NHANVIEN");

                    b.Navigation("NhanVien");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ToaXe", b =>
                {
                    b.HasOne("NhaTrangRailTicket.Domain.Entities.ChuyenTau", "ChuyenTau")
                        .WithMany("DanhSachToaXe")
                        .HasForeignKey("MaChuyenTau")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_TOAXE_CHUYENTAU");

                    b.Navigation("ChuyenTau");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.VeTau", b =>
                {
                    b.HasOne("NhaTrangRailTicket.Domain.Entities.ChinhSachUuDai", "ChinhSachUuDai")
                        .WithMany()
                        .HasForeignKey("MaChinhSach")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_VETAU_CHINHSACH");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.ChoNgoi", "ChoNgoi")
                        .WithMany()
                        .HasForeignKey("MaCho")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_VETAU_CHONGOI");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.ChuyenTau", "ChuyenTau")
                        .WithMany()
                        .HasForeignKey("MaChuyenTau")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_VETAU_CHUYENTAU");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.GiaoDichThanhToan", "GiaoDichThanhToan")
                        .WithMany("DanhSachVeTau")
                        .HasForeignKey("MaGiaoDich")
                        .OnDelete(DeleteBehavior.NoAction)
                        .HasConstraintName("FK_VETAU_GIAODICH");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.HanhKhach", "HanhKhach")
                        .WithMany()
                        .HasForeignKey("MaHanhKhach")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_VETAU_HANHKHACH");

                    b.HasOne("NhaTrangRailTicket.Domain.Entities.NhanVien", "NhanVien")
                        .WithMany()
                        .HasForeignKey("MaNhanVien")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("FK_VETAU_NHANVIEN");

                    b.Navigation("ChinhSachUuDai");

                    b.Navigation("ChoNgoi");

                    b.Navigation("ChuyenTau");

                    b.Navigation("GiaoDichThanhToan");

                    b.Navigation("HanhKhach");

                    b.Navigation("NhanVien");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.CaTruc", b =>
                {
                    b.Navigation("DanhSachGiaoDich");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ChuyenTau", b =>
                {
                    b.Navigation("DanhSachToaXe");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.GiaoDichThanhToan", b =>
                {
                    b.Navigation("DanhSachVeTau");
                });

            modelBuilder.Entity("NhaTrangRailTicket.Domain.Entities.ToaXe", b =>
                {
                    b.Navigation("DanhSachChoNgoi");
                });
#pragma warning restore 612, 618
        }
    }
}
