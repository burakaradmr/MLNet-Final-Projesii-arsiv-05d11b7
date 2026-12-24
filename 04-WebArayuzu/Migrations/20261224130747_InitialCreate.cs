using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _04_WebArayuzu.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TahminKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tur = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Girdi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Sonuc = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TahminKayitlari", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TahminKayitlari_Created",
                table: "TahminKayitlari",
                column: "Created");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TahminKayitlari");
        }
    }
}
