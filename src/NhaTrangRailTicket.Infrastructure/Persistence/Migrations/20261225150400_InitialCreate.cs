using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NhaTrangRailTicket.Infrastructure.Persistence.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CHINHSACH_UUDAI",
                columns: table => new
                {
                    MaChinhSach = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenDoiTuong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TyLeGiamGia = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    DieuKienApDung = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrangThaiApDung = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHINHSACH_UUDAI", x => x.MaChinhSach);
                    table.CheckConstraint("CK_CHINHSACH_UUDAI_TyLeGiamGia", "TyLeGiamGia BETWEEN 0 AND 100");
                });

            migrationBuilder.CreateTable(
                name: "CHUYENTAU",
                columns: table => new
                {
                    MaChuyenTau = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MacTau = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    GaDi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GaDen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayKhoiHanh = table.Column<DateOnly>(type: "date", nullable: false),
                    GioXuatPhat = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    TrangThaiChuyen = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHUYENTAU", x => x.MaChuyenTau);
                });

            migrationBuilder.CreateTable(
                name: "HANHKHACH",
                columns: table => new
                {
                    MaHanhKhach = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LoaiGiayTo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SoGiayTo_NgaySinh = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HANHKHACH", x => x.MaHanhKhach);
                });

            migrationBuilder.CreateTable(
                name: "NHANVIEN",
                columns: table => new
                {
                    MaNhanVien = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoTenNV = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CuaSoLamViec = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TrangThaiLamViec = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhauHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoLanSaiMatKhau = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0")
                        .Annotation("Relational:DefaultConstraintName", "DF_NHANVIEN_SoLanSai"),
                    BiKhoaDen = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHANVIEN", x => x.MaNhanVien);
                    table.UniqueConstraint("UQ_NHANVIEN_TenDangNhap", x => x.TenDangNhap);
                    table.CheckConstraint("CK_NHANVIEN_SoLanSai", "SoLanSaiMatKhau >= 0");
                    table.CheckConstraint("CK_NHANVIEN_VaiTro", "VaiTro IN (N'NV bán vé', N'Kế toán', N'Trực ban')");
                });

            migrationBuilder.CreateTable(
                name: "TOAXE",
                columns: table => new
                {
                    MaToa = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaChuyenTau = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SoToa = table.Column<int>(type: "int", nullable: false),
                    LoaiToa = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SoLuongCho = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TOAXE", x => x.MaToa);
                    table.UniqueConstraint("UQ_TOAXE_Chuyen_SoToa", x => new { x.MaChuyenTau, x.SoToa });
                    table.CheckConstraint("CK_TOAXE_SoLuongCho", "SoLuongCho > 0");
                    table.CheckConstraint("CK_TOAXE_SoToa", "SoToa > 0");
                    table.ForeignKey(
                        name: "FK_TOAXE_CHUYENTAU",
                        column: x => x.MaChuyenTau,
                        principalTable: "CHUYENTAU",
                        principalColumn: "MaChuyenTau");
                });

            migrationBuilder.CreateTable(
                name: "CATRUC",
                columns: table => new
                {
                    MaCaTruc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaNV_BanVe = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaNV_KeToan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NgayTruc = table.Column<DateOnly>(type: "date", nullable: false),
                    TenCa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GioBatDau = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    GioKetThuc = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    TongTienMatThucThu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValueSql: "0")
                        .Annotation("Relational:DefaultConstraintName", "DF_CATRUC_TienMat"),
                    TongTienChuyenKhoan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValueSql: "0")
                        .Annotation("Relational:DefaultConstraintName", "DF_CATRUC_ChuyenKhoan"),
                    SoLuongVeHong = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0")
                        .Annotation("Relational:DefaultConstraintName", "DF_CATRUC_VeHong"),
                    TrangThaiChotCa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CATRUC", x => x.MaCaTruc);
                    table.CheckConstraint("CK_CATRUC_ChuyenKhoan", "TongTienChuyenKhoan >= 0");
                    table.CheckConstraint("CK_CATRUC_TienMat", "TongTienMatThucThu >= 0");
                    table.CheckConstraint("CK_CATRUC_TrangThai", "TrangThaiChotCa IN (N'Đang mở', N'Đã chốt bàn giao')");
                    table.CheckConstraint("CK_CATRUC_VeHong", "SoLuongVeHong >= 0");
                    table.ForeignKey(
                        name: "FK_CATRUC_NV_BanVe",
                        column: x => x.MaNV_BanVe,
                        principalTable: "NHANVIEN",
                        principalColumn: "MaNhanVien");
                    table.ForeignKey(
                        name: "FK_CATRUC_NV_KeToan",
                        column: x => x.MaNV_KeToan,
                        principalTable: "NHANVIEN",
                        principalColumn: "MaNhanVien");
                });

            migrationBuilder.CreateTable(
                name: "NHATKY_HETHONG",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNhanVien = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_NHATKY_ThoiGian"),
                    HanhDong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenBang = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    KhoaBanGhi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DuLieuCu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuLieuMoi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHATKY_HETHONG", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NHATKY_NHANVIEN",
                        column: x => x.MaNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "MaNhanVien");
                });

            migrationBuilder.CreateTable(
                name: "CHONGOI",
                columns: table => new
                {
                    MaCho = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaToa = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SoCho = table.Column<int>(type: "int", nullable: false),
                    ViTriTang = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DonGiaGoc = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThaiCho = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GiuTamHetHan = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHONGOI", x => x.MaCho);
                    table.UniqueConstraint("UQ_CHONGOI_Toa_SoCho", x => new { x.MaToa, x.SoCho });
                    table.CheckConstraint("CK_CHONGOI_DonGiaGoc", "DonGiaGoc >= 0");
                    table.CheckConstraint("CK_CHONGOI_SoCho", "SoCho > 0");
                    table.CheckConstraint("CK_CHONGOI_TrangThaiCho", "TrangThaiCho IN (N'Trống', N'Giữ tạm', N'Đã bán')");
                    table.ForeignKey(
                        name: "FK_CHONGOI_TOAXE",
                        column: x => x.MaToa,
                        principalTable: "TOAXE",
                        principalColumn: "MaToa");
                });

            migrationBuilder.CreateTable(
                name: "GIAODICH_TT",
                columns: table => new
                {
                    MaGiaoDich = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaCaTruc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PhuongThucTT = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SoTienThanhToan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaThamChieuNH = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ThoiGianGiaoDich = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    TrangThaiDoiSoat = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GIAODICH_TT", x => x.MaGiaoDich);
                    table.CheckConstraint("CK_GIAODICH_TT_DoiSoat", "TrangThaiDoiSoat IN (N'Chưa đối soát', N'Đã khớp')");
                    table.CheckConstraint("CK_GIAODICH_TT_PhuongThuc", "PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản QR', N'POS')");
                    table.CheckConstraint("CK_GIAODICH_TT_SoTien", "SoTienThanhToan > 0");
                    table.ForeignKey(
                        name: "FK_GIAODICH_TT_CATRUC",
                        column: x => x.MaCaTruc,
                        principalTable: "CATRUC",
                        principalColumn: "MaCaTruc");
                });

            migrationBuilder.CreateTable(
                name: "VETAU",
                columns: table => new
                {
                    MaVe = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaChinhSach = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaCho = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaChuyenTau = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaHanhKhach = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaGiaoDich = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    MaNhanVien = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaDatCho = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaTraCuuHoaDon = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ChuoiQRCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    GiaVeGoc = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TienGiamGia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayGioLap = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    TrangThaiVe = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VETAU", x => x.MaVe);
                    table.CheckConstraint("CK_VETAU_GiaVeGoc", "GiaVeGoc >= 0");
                    table.CheckConstraint("CK_VETAU_ThanhTien", "ThanhTien >= 0 AND ThanhTien = GiaVeGoc - TienGiamGia");
                    table.CheckConstraint("CK_VETAU_TienGiamGia", "TienGiamGia >= 0");
                    table.CheckConstraint("CK_VETAU_TrangThai", "TrangThaiVe IN (N'Giữ tạm', N'Đã in', N'Phôi hỏng', N'Đã hủy')");
                    table.ForeignKey(
                        name: "FK_VETAU_CHINHSACH",
                        column: x => x.MaChinhSach,
                        principalTable: "CHINHSACH_UUDAI",
                        principalColumn: "MaChinhSach");
                    table.ForeignKey(
                        name: "FK_VETAU_CHONGOI",
                        column: x => x.MaCho,
                        principalTable: "CHONGOI",
                        principalColumn: "MaCho");
                    table.ForeignKey(
                        name: "FK_VETAU_CHUYENTAU",
                        column: x => x.MaChuyenTau,
                        principalTable: "CHUYENTAU",
                        principalColumn: "MaChuyenTau");
                    table.ForeignKey(
                        name: "FK_VETAU_GIAODICH",
                        column: x => x.MaGiaoDich,
                        principalTable: "GIAODICH_TT",
                        principalColumn: "MaGiaoDich");
                    table.ForeignKey(
                        name: "FK_VETAU_HANHKHACH",
                        column: x => x.MaHanhKhach,
                        principalTable: "HANHKHACH",
                        principalColumn: "MaHanhKhach");
                    table.ForeignKey(
                        name: "FK_VETAU_NHANVIEN",
                        column: x => x.MaNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "MaNhanVien");
                });

            migrationBuilder.CreateTable(
                name: "BIENBAN_DOITRA",
                columns: table => new
                {
                    MaBienBan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaNhanVien = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaVe = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaVeMoi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LoaiYeuCau = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ThoiGianYeuCau = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TyLeKhauTru = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SoTienKhauTru = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoTienHoanTra = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThaiPheDuyet = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BIENBAN_DOITRA", x => x.MaBienBan);
                    table.UniqueConstraint("UQ_BIENBAN_MaVe", x => x.MaVe);
                    table.CheckConstraint("CK_BIENBAN_LoaiYeuCau", "LoaiYeuCau IN (N'Đổi vé', N'Trả vé')");
                    table.CheckConstraint("CK_BIENBAN_SoTienHoanTra", "SoTienHoanTra >= 0");
                    table.CheckConstraint("CK_BIENBAN_SoTienKhauTru", "SoTienKhauTru >= 0");
                    table.CheckConstraint("CK_BIENBAN_TrangThai", "TrangThaiPheDuyet IN (N'Chờ duyệt', N'Đã hoàn tiền', N'Đã đổi vé')");
                    table.CheckConstraint("CK_BIENBAN_TyLeKhauTru", "TyLeKhauTru BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_BIENBAN_NHANVIEN",
                        column: x => x.MaNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "MaNhanVien");
                    table.ForeignKey(
                        name: "FK_BIENBAN_VE_CU",
                        column: x => x.MaVe,
                        principalTable: "VETAU",
                        principalColumn: "MaVe");
                    table.ForeignKey(
                        name: "FK_BIENBAN_VE_MOI",
                        column: x => x.MaVeMoi,
                        principalTable: "VETAU",
                        principalColumn: "MaVe");
                });

            migrationBuilder.CreateIndex(
                name: "UX_VETAU_ActiveSeat",
                table: "VETAU",
                columns: new[] { "MaChuyenTau", "MaCho" },
                unique: true,
                filter: "TrangThaiVe IN (N'Giữ tạm', N'Đã in')");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BIENBAN_DOITRA");

            migrationBuilder.DropTable(
                name: "NHATKY_HETHONG");

            migrationBuilder.DropTable(
                name: "VETAU");

            migrationBuilder.DropTable(
                name: "CHINHSACH_UUDAI");

            migrationBuilder.DropTable(
                name: "CHONGOI");

            migrationBuilder.DropTable(
                name: "GIAODICH_TT");

            migrationBuilder.DropTable(
                name: "HANHKHACH");

            migrationBuilder.DropTable(
                name: "TOAXE");

            migrationBuilder.DropTable(
                name: "CATRUC");

            migrationBuilder.DropTable(
                name: "CHUYENTAU");

            migrationBuilder.DropTable(
                name: "NHANVIEN");
        }
    }
}
