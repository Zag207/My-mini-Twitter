using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MediaAttachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MediaForPost_PostId",
                table: "MediaForPost");

            migrationBuilder.RenameColumn(
                name: "MediaUrl",
                table: "MediaForPost",
                newName: "S3Key");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "MediaForPost",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "MediaForPost",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MediaForPost_PostId",
                table: "MediaForPost",
                column: "PostId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MediaForPost_PostId",
                table: "MediaForPost");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "MediaForPost");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "MediaForPost");

            migrationBuilder.RenameColumn(
                name: "S3Key",
                table: "MediaForPost",
                newName: "MediaUrl");

            migrationBuilder.CreateIndex(
                name: "IX_MediaForPost_PostId",
                table: "MediaForPost",
                column: "PostId",
                unique: true);
        }
    }
}
