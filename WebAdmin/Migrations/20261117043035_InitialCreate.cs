using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAdmin.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "loai_xe",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ten_loai_xe = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    mo_ta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loai_xe", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "nguoi_dung",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ten_dang_nhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    mat_khau_hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ho_ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    vai_tro = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    trang_thai = table.Column<bool>(type: "bit", nullable: false),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nguoi_dung", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "the_nfc",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ma_in_tren_the = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ngay_cap = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_the_nfc", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bang_gia",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    loai_xe_id = table.Column<int>(type: "int", nullable: false),
                    loai_bang_gia = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    gia_co_ban = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    so_gio_block_dau = table.Column<int>(type: "int", nullable: false),
                    gia_block_tiep_theo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    phu_phi_dem = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bang_gia", x => x.id);
                    table.ForeignKey(
                        name: "FK_bang_gia_loai_xe_loai_xe_id",
                        column: x => x.loai_xe_id,
                        principalTable: "loai_xe",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "phien_gui_xe",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    the_nfc_id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    loai_xe_id = table.Column<int>(type: "int", nullable: false),
                    bien_so = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    thoi_gian_vao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    nhan_vien_vao_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    thoi_gian_ra = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nhan_vien_ra_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    so_tien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ghi_chu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_phien_gui_xe", x => x.id);
                    table.ForeignKey(
                        name: "FK_phien_gui_xe_loai_xe_loai_xe_id",
                        column: x => x.loai_xe_id,
                        principalTable: "loai_xe",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_phien_gui_xe_nguoi_dung_nhan_vien_ra_id",
                        column: x => x.nhan_vien_ra_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_phien_gui_xe_nguoi_dung_nhan_vien_vao_id",
                        column: x => x.nhan_vien_vao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.InsertData(
                table: "loai_xe",
                columns: new[] { "id", "mo_ta", "ten_loai_xe" },
                values: new object[,]
                {
                    { 1, "Các loại xe máy, xe tay ga, xe số", "Xe máy" },
                    { 2, "Xe ô tô con dưới 9 chỗ", "Xe ô tô 4-7 chỗ" },
                    { 3, "Xe đạp thường và xe đạp điện", "Xe đạp / Xe điện" }
                });

            migrationBuilder.InsertData(
                table: "nguoi_dung",
                columns: new[] { "id", "ho_ten", "mat_khau_hash", "ngay_tao", "ten_dang_nhap", "trang_thai", "vai_tro" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Quản Trị Viên", "$2a$11$L.LfaUIUCCVXDGUQo.otZ.IE5sDVc5s05VwqqZEoo746ZEA6JBj0i", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin", true, "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Nhân Viên Trực Cổng 1", "$2a$11$m6KQxoLTvwoVcm8PkP9p8OXUC1sQaBfJ8dH.Wxj.EGOGfYKU5r.6W", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "nhanvien1", true, "NhanVien" }
                });

            migrationBuilder.InsertData(
                table: "bang_gia",
                columns: new[] { "id", "gia_block_tiep_theo", "gia_co_ban", "loai_bang_gia", "loai_xe_id", "phu_phi_dem", "so_gio_block_dau" },
                values: new object[,]
                {
                    { 1, 2000m, 5000m, "TheoLuot", 1, 5000m, 4 },
                    { 2, 10000m, 25000m, "TheoGio", 2, 30000m, 2 },
                    { 3, 1000m, 2000m, "TheoLuot", 3, 2000m, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_bang_gia_loai_xe_id",
                table: "bang_gia",
                column: "loai_xe_id");

            migrationBuilder.CreateIndex(
                name: "IX_nguoi_dung_ten_dang_nhap",
                table: "nguoi_dung",
                column: "ten_dang_nhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_phien_gui_xe_loai_xe_id",
                table: "phien_gui_xe",
                column: "loai_xe_id");

            migrationBuilder.CreateIndex(
                name: "IX_phien_gui_xe_nhan_vien_ra_id",
                table: "phien_gui_xe",
                column: "nhan_vien_ra_id");

            migrationBuilder.CreateIndex(
                name: "IX_phien_gui_xe_nhan_vien_vao_id",
                table: "phien_gui_xe",
                column: "nhan_vien_vao_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bang_gia");

            migrationBuilder.DropTable(
                name: "phien_gui_xe");

            migrationBuilder.DropTable(
                name: "the_nfc");

            migrationBuilder.DropTable(
                name: "loai_xe");

            migrationBuilder.DropTable(
                name: "nguoi_dung");
        }
    }
}
