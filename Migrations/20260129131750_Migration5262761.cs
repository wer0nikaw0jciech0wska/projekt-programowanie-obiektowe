using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project.Migrations
{
    /// <inheritdoc />
    public partial class Migration5262761 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Note",
                table: "MyCollection");

            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "MyCollection",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adres",
                table: "MyCollection");

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "MyCollection",
                type: "text",
                nullable: true);
        }
    }
}
