using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Catchat.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ChatMessages",
                columns: new[] { "Id", "ChatRoomId", "DateTimeSent", "Message", "ProfileId" },
                values: new object[,]
                {
                    { new Guid("143894be-06cf-4e2a-aa60-c89f509bcdc2"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 4, 2, 21, 961, DateTimeKind.Utc).AddTicks(6170), "Move over, you are hogging the best spot!", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("2a2a0fab-e99a-4a4b-bb7a-0c6c2c602c41"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 6, 2, 4, 4, 21, 961, DateTimeKind.Utc).AddTicks(6195), "Has anyone tried the new cardboard flavor? It's amazing.", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("55a3e4b6-95ba-47bf-bbd2-0ce119178828"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 4, 1, 21, 961, DateTimeKind.Utc).AddTicks(5537), "It's dark in here, but the blankets are incredibly soft.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") }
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

            migrationBuilder.InsertData(
                table: "FavoriteFoodPics",
                columns: new[] { "Id", "Index" },
                values: new object[,]
                {
                    { 1, 0 },
                    { 2, 1 },
                    { 3, 2 }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ChatMessages",
                keyColumn: "Id",
                keyValue: new Guid("143894be-06cf-4e2a-aa60-c89f509bcdc2"));

            migrationBuilder.DeleteData(
                table: "ChatMessages",
                keyColumn: "Id",
                keyValue: new Guid("2a2a0fab-e99a-4a4b-bb7a-0c6c2c602c41"));

            migrationBuilder.DeleteData(
                table: "ChatMessages",
                keyColumn: "Id",
                keyValue: new Guid("55a3e4b6-95ba-47bf-bbd2-0ce119178828"));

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
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FavoriteFoodPics",
                keyColumn: "Id",
                keyValue: 3);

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
        }
    }
}
