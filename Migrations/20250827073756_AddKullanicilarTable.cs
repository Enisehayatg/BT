using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BT.Migrations
{
    /// <inheritdoc />
    public partial class AddKullanicilarTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adet",
                table: "ArizaBildir");

            migrationBuilder.DropColumn(
                name: "CihazTuru",
                table: "ArizaBildir");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "ArizaBildir");

            migrationBuilder.DropColumn(
                name: "Gerekce",
                table: "ArizaBildir");

            migrationBuilder.DropColumn(
                name: "Kullanici",
                table: "ArizaBildir");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "ArizaBildir");

            migrationBuilder.DropColumn(
                name: "Tarih",
                table: "ArizaBildir");

            migrationBuilder.RenameColumn(
                name: "Log",
                table: "ArizaBildir",
                newName: "Cihaz");

            migrationBuilder.AlterColumn<string>(
                name: "Oncelik",
                table: "ArizaBildir",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "ArizaBildir",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ArizaTur",
                table: "ArizaBildir",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "ArizaBildir");

            migrationBuilder.DropColumn(
                name: "ArizaTur",
                table: "ArizaBildir");

            migrationBuilder.RenameColumn(
                name: "Cihaz",
                table: "ArizaBildir",
                newName: "Log");

            migrationBuilder.AlterColumn<string>(
                name: "Oncelik",
                table: "ArizaBildir",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "Adet",
                table: "ArizaBildir",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CihazTuru",
                table: "ArizaBildir",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "ArizaBildir",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Gerekce",
                table: "ArizaBildir",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Kullanici",
                table: "ArizaBildir",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "ArizaBildir",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "Tarih",
                table: "ArizaBildir",
                type: "datetime2",
                nullable: true);
        }
    }
}
