using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cards.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddKeycloakIdToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_ChatId",
                table: "users");

            migrationBuilder.AlterColumn<long>(
                name: "ChatId",
                table: "users",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "KeycloakId",
                table: "users",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_users_ChatId",
                table: "users",
                column: "ChatId",
                unique: true,
                filter: "`ChatId` IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_users_KeycloakId",
                table: "users",
                column: "KeycloakId",
                unique: true,
                filter: "`KeycloakId` IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_ChatId",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_KeycloakId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "KeycloakId",
                table: "users");

            migrationBuilder.AlterColumn<long>(
                name: "ChatId",
                table: "users",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_ChatId",
                table: "users",
                column: "ChatId",
                unique: true);
        }
    }
}
