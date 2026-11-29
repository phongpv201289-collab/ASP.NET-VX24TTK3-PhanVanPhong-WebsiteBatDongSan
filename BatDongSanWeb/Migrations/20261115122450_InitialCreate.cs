using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BatDongSanWeb.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoaiBatDongSan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiBatDongSan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    MatKhauHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    VaiTro = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false, defaultValue: "KhachHang"),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDung", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BatDongSan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiGiaoDich = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Gia = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    DienTich = table.Column<double>(type: "float", nullable: false),
                    TinhThanh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    QuanHuyen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    SoPhongNgu = table.Column<int>(type: "int", nullable: true),
                    SoPhongTam = table.Column<int>(type: "int", nullable: true),
                    HuongNha = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    PhapLy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TrangThai = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false, defaultValue: "ChoDuyet"),
                    LyDoTuChoi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LuotXem = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    NgayDang = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    NguoiDungId = table.Column<int>(type: "int", nullable: false),
                    LoaiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatDongSan", x => x.Id);
                    table.CheckConstraint("CK_BDS_DienTich", "[DienTich] > 0");
                    table.CheckConstraint("CK_BDS_Gia", "[Gia] > 0");
                    table.CheckConstraint("CK_BDS_GiaoDich", "[LoaiGiaoDich] IN ('Ban','ChoThue')");
                    table.CheckConstraint("CK_BDS_TrangThai", "[TrangThai] IN ('ChoDuyet','DaDuyet','TuChoi')");
                    table.ForeignKey(
                        name: "FK_BatDongSan_LoaiBatDongSan_LoaiId",
                        column: x => x.LoaiId,
                        principalTable: "LoaiBatDongSan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatDongSan_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnhBatDongSan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatDongSanId = table.Column<int>(type: "int", nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LaAnhChinh = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnhBatDongSan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnhBatDongSan_BatDongSan_BatDongSanId",
                        column: x => x.BatDongSanId,
                        principalTable: "BatDongSan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LienHe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatDongSanId = table.Column<int>(type: "int", nullable: false),
                    NguoiGuiId = table.Column<int>(type: "int", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DaXuLy = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    NgayGui = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LienHe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LienHe_BatDongSan_BatDongSanId",
                        column: x => x.BatDongSanId,
                        principalTable: "BatDongSan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LienHe_NguoiDung_NguoiGuiId",
                        column: x => x.NguoiGuiId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "YeuThich",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiDungId = table.Column<int>(type: "int", nullable: false),
                    BatDongSanId = table.Column<int>(type: "int", nullable: false),
                    NgayThem = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YeuThich", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YeuThich_BatDongSan_BatDongSanId",
                        column: x => x.BatDongSanId,
                        principalTable: "BatDongSan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_YeuThich_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnhBatDongSan_BatDongSanId",
                table: "AnhBatDongSan",
                column: "BatDongSanId");

            migrationBuilder.CreateIndex(
                name: "IX_BatDongSan_LoaiGiaoDich_TinhThanh",
                table: "BatDongSan",
                columns: new[] { "LoaiGiaoDich", "TinhThanh" });

            migrationBuilder.CreateIndex(
                name: "IX_BatDongSan_LoaiId",
                table: "BatDongSan",
                column: "LoaiId");

            migrationBuilder.CreateIndex(
                name: "IX_BatDongSan_NguoiDungId",
                table: "BatDongSan",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_BatDongSan_TrangThai_NgayDang",
                table: "BatDongSan",
                columns: new[] { "TrangThai", "NgayDang" });

            migrationBuilder.CreateIndex(
                name: "IX_LienHe_BatDongSanId",
                table: "LienHe",
                column: "BatDongSanId");

            migrationBuilder.CreateIndex(
                name: "IX_LienHe_NguoiGuiId",
                table: "LienHe",
                column: "NguoiGuiId");

            migrationBuilder.CreateIndex(
                name: "IX_LoaiBatDongSan_TenLoai",
                table: "LoaiBatDongSan",
                column: "TenLoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDung_Email",
                table: "NguoiDung",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_YeuThich_BatDongSanId",
                table: "YeuThich",
                column: "BatDongSanId");

            migrationBuilder.CreateIndex(
                name: "IX_YeuThich_NguoiDungId_BatDongSanId",
                table: "YeuThich",
                columns: new[] { "NguoiDungId", "BatDongSanId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnhBatDongSan");

            migrationBuilder.DropTable(
                name: "LienHe");

            migrationBuilder.DropTable(
                name: "YeuThich");

            migrationBuilder.DropTable(
                name: "BatDongSan");

            migrationBuilder.DropTable(
                name: "LoaiBatDongSan");

            migrationBuilder.DropTable(
                name: "NguoiDung");
        }
    }
}
