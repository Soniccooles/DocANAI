using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocANAI.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFormatRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "roles",
                table: "format",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "format",
                keyColumn: "extension",
                keyValue: ".docx",
                column: "roles",
                value: 3);

            migrationBuilder.UpdateData(
                table: "format",
                keyColumn: "extension",
                keyValue: ".md",
                column: "roles",
                value: 1);

            migrationBuilder.UpdateData(
                table: "format",
                keyColumn: "extension",
                keyValue: ".pdf",
                column: "roles",
                value: 1);

            migrationBuilder.UpdateData(
                table: "format",
                keyColumn: "extension",
                keyValue: ".txt",
                column: "roles",
                value: 1);

            migrationBuilder.UpdateData(
                table: "format",
                keyColumn: "extension",
                keyValue: ".xlsx",
                column: "roles",
                value: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "roles",
                table: "format");
        }
    }
}
