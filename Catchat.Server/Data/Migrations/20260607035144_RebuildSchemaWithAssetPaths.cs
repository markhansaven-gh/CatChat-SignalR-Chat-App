using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Catchat.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class RebuildSchemaWithAssetPaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Index",
                table: "ProfilePics");

            migrationBuilder.DropColumn(
                name: "ChatRoomLobbyPicId",
                table: "ChatRooms");

            migrationBuilder.AddColumn<string>(
                name: "PNGFilePath",
                table: "ProfilePics",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PNGFilePath",
                table: "ChatRooms",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "ChatRooms",
                columns: new[] { "Id", "MaxCatsAllowed", "Name", "PNGFilePath" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), 2, "The Closet", "img_chatrooms_thecloset.png" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 5, "The Scratching Post", "img_chatrooms_thescratchingpost.png" }
                });

            migrationBuilder.InsertData(
                table: "ProfilePics",
                columns: new[] { "Id", "Gender", "PNGFilePath" },
                values: new object[,]
                {
                    { 1, 0, "Img_CatProfPics_Male_1.png" },
                    { 2, 0, "Img_CatProfPics_Male_2.png" },
                    { 3, 0, "Img_CatProfPics_Male_3.png" },
                    { 4, 0, "Img_CatProfPics_Male_4.png" },
                    { 5, 0, "Img_CatProfPics_Male_5.png" },
                    { 6, 0, "Img_CatProfPics_Male_6.png" },
                    { 7, 0, "Img_CatProfPics_Male_7.png" },
                    { 8, 1, "Img_CatProfPics_Fem_1.png" },
                    { 9, 1, "Img_CatProfPics_Fem_2.png" },
                    { 10, 1, "Img_CatProfPics_Fem_3.png" },
                    { 11, 1, "Img_CatProfPics_Fem_4.png" },
                    { 12, 1, "Img_CatProfPics_Fem_5.png" },
                    { 13, 1, "Img_CatProfPics_Fem_6.png" },
                    { 14, 1, "Img_CatProfPics_Fem_7.png" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ChatRooms",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "ChatRooms",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ProfilePics",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DropColumn(
                name: "PNGFilePath",
                table: "ProfilePics");

            migrationBuilder.DropColumn(
                name: "PNGFilePath",
                table: "ChatRooms");

            migrationBuilder.AddColumn<int>(
                name: "Index",
                table: "ProfilePics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ChatRoomLobbyPicId",
                table: "ChatRooms",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
