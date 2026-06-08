using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Catchat.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIndexAndSeedFavoriteFoods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ChatMessages",
                keyColumn: "Id",
                keyValue: new Guid("f1111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "ChatMessages",
                keyColumn: "Id",
                keyValue: new Guid("f2222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "ChatMessages",
                keyColumn: "Id",
                keyValue: new Guid("f3333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "ChatRoomLobbyPics",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ChatRoomLobbyPics",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ChatRoomLobbyPics",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ChatRoomLobbyPics",
                keyColumn: "Id",
                keyValue: 4);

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
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.DropColumn(
                name: "Index",
                table: "FavoriteFoodPics");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "FavoriteFoodPics",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "FavoriteFoodPics",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PNGFilePath",
                table: "FavoriteFoodPics",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name", "PNGFilePath" },
                values: new object[] { "Just a handful of dry cat food for you.", "Dry Cat Food", "Img_CatFoodPics_1_DryCatFood.png" });

            migrationBuilder.UpdateData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name", "PNGFilePath" },
                values: new object[] { "The noble squirrel.", "Squirrel", "Img_CatFoodPics_2_Squirrel.png" });

            migrationBuilder.UpdateData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name", "PNGFilePath" },
                values: new object[] { "This cat likes to eat birds.", "Bird", "Img_CatFoodPics_3_Bird.png" });

            migrationBuilder.InsertData(
                table: "FavoriteFoodPics",
                columns: new[] { "Id", "Description", "Name", "PNGFilePath" },
                values: new object[,]
                {
                    { 4, "A can of tuna.", "Tuna", "Img_CatFoodPics_4_Tuna.png" },
                    { 5, "Brand name premium Nya Mix.", "Nya Mix", "Img_CatFoodPics_5_NyaMix.png" },
                    { 6, "Crafty lil' fellers aren't they?", "Field Mouse", "Img_CatFoodPics_6_FieldMouse.png" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "FavoriteFoodPics");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "FavoriteFoodPics");

            migrationBuilder.DropColumn(
                name: "PNGFilePath",
                table: "FavoriteFoodPics");

            migrationBuilder.AddColumn<int>(
                name: "Index",
                table: "FavoriteFoodPics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "ChatMessages",
                columns: new[] { "Id", "ChatRoomId", "DateTimeSent", "Message", "ProfileId" },
                values: new object[,]
                {
                    { new Guid("f1111111-1111-1111-1111-111111111111"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), "It's dark in here, but the blankets are incredibly soft.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("f2222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 0, 1, 0, 0, DateTimeKind.Utc), "Move over, you are hogging the best spot!", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("f3333333-3333-3333-3333-333333333333"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 6, 2, 0, 2, 0, 0, DateTimeKind.Utc), "Has anyone tried the new cardboard flavor? It's amazing.", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") }
                });

            migrationBuilder.InsertData(
                table: "ChatRoomLobbyPics",
                columns: new[] { "Id", "Index", "Name" },
                values: new object[,]
                {
                    { 1, 0, "Closet Background" },
                    { 2, 1, "Scratchpad Background" },
                    { 3, 2, "Lobby Background 3" },
                    { 4, 3, "Lobby Background 4" }
                });

            migrationBuilder.InsertData(
                table: "ChatRooms",
                columns: new[] { "Id", "ChatRoomLobbyPicId", "MaxCatsAllowed", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), 1, 5, "The Closet" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 2, 12, "The Scratchpad" }
                });

            migrationBuilder.UpdateData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 1,
                column: "Index",
                value: 0);

            migrationBuilder.UpdateData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 2,
                column: "Index",
                value: 1);

            migrationBuilder.UpdateData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 3,
                column: "Index",
                value: 2);

            migrationBuilder.InsertData(
                table: "ProfilePics",
                columns: new[] { "Id", "Gender", "Index" },
                values: new object[,]
                {
                    { 1, 0, 0 },
                    { 2, 0, 1 },
                    { 3, 1, 0 },
                    { 4, 1, 1 }
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "Email", "FavoriteFoodId", "Gender", "LoginAlias", "LoginPassword", "ProfilePicId" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "meowtholomew@catchat.com", 1, 0, "Meowtholomew III", "SecurePassword1!", 1 },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "goldsworth@catchat.com", 2, 1, "Goldsworth", "SecurePassword2!", 3 },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "jalapeno@catchat.com", 3, 0, "Jalapeno", "SecurePassword3!", 2 }
                });
        }
    }
}
