using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BT.Migrations
{
    /// <inheritdoc />
    public partial class YeniSutunlarEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TalepTarihi",
                table: "ArizaBildir",
                newName: "Tarih");

            migrationBuilder.RenameColumn(
                name: "KullaniciAdi",
                table: "ArizaBildir",
                newName: "Model");

            migrationBuilder.RenameColumn(
                name: "Cihaz",
                table: "ArizaBildir",
                newName: "Kullanici");

            migrationBuilder.RenameColumn(
                name: "ArizaTur",
                table: "ArizaBildir",
                newName: "CihazTuru");

            migrationBuilder.RenameColumn(
                name: "Aciklama",
                table: "ArizaBildir",
                newName: "Gerekce");

            migrationBuilder.AddColumn<int>(
                name: "Adet",
                table: "ArizaBildir",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adet",
                table: "ArizaBildir");

            migrationBuilder.RenameColumn(
                name: "Tarih",
                table: "ArizaBildir",
                newName: "TalepTarihi");

            migrationBuilder.RenameColumn(
                name: "Model",
                table: "ArizaBildir",
                newName: "KullaniciAdi");

            migrationBuilder.RenameColumn(
                name: "Kullanici",
                table: "ArizaBildir",
                newName: "Cihaz");

            migrationBuilder.RenameColumn(
                name: "Gerekce",
                table: "ArizaBildir",
                newName: "Aciklama");

            migrationBuilder.RenameColumn(
                name: "CihazTuru",
                table: "ArizaBildir",
                newName: "ArizaTur");
        }
    }
}
