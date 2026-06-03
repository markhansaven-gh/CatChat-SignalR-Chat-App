using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Catchat.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedingData_Try2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "ChatMessages",
                columns: new[] { "Id", "ChatRoomId", "DateTimeSent", "Message", "ProfileId" },
                values: new object[,]
                {
                    { new Guid("f1111111-1111-1111-1111-111111111111"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), "It's dark in here, but the blankets are incredibly soft.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("f2222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 0, 1, 0, 0, DateTimeKind.Utc), "Move over, you are hogging the best spot!", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("f3333333-3333-3333-3333-333333333333"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 6, 2, 0, 2, 0, 0, DateTimeKind.Utc), "Has anyone tried the new cardboard flavor? It's amazing.", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "ChatMessages",
                columns: new[] { "Id", "ChatRoomId", "DateTimeSent", "Message", "ProfileId" },
                values: new object[,]
                {
                    { new Guid("143894be-06cf-4e2a-aa60-c89f509bcdc2"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 4, 2, 21, 961, DateTimeKind.Utc).AddTicks(6170), "Move over, you are hogging the best spot!", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("2a2a0fab-e99a-4a4b-bb7a-0c6c2c602c41"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 6, 2, 4, 4, 21, 961, DateTimeKind.Utc).AddTicks(6195), "Has anyone tried the new cardboard flavor? It's amazing.", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("55a3e4b6-95ba-47bf-bbd2-0ce119178828"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 2, 4, 1, 21, 961, DateTimeKind.Utc).AddTicks(5537), "It's dark in here, but the blankets are incredibly soft.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") }
                });
        }
    }
}
