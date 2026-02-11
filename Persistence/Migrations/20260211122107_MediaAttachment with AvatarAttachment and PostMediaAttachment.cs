using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MediaAttachmentwithAvatarAttachmentandPostMediaAttachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "Users");

            migrationBuilder.AlterColumn<Guid>(
                name: "PostId",
                table: "MediaForPost",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "MediaForPost",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<int>(
                name: "Discriminator",
                table: "MediaForPost",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "MediaForPost",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MediaForPost_UserId",
                table: "MediaForPost",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MediaForPost_Users_UserId",
                table: "MediaForPost",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaForPost_Users_UserId",
                table: "MediaForPost");

            migrationBuilder.DropIndex(
                name: "IX_MediaForPost_UserId",
                table: "MediaForPost");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "MediaForPost");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "MediaForPost");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MediaForPost");

            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PostId",
                table: "MediaForPost",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
