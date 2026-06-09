using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catchat.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewProfileSayingAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Saying",
                table: "Profiles",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Saying",
                table: "Profiles");
        }
    }
}
