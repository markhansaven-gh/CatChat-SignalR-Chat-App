using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catchat.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPrfPcIdToChatMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProfilePicId",
                table: "ChatMessages",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilePicId",
                table: "ChatMessages");
        }
    }
}
