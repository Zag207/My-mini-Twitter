using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameMediaForPosttoMediaAttachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaForPost_Posts_PostId",
                table: "MediaForPost");

            migrationBuilder.DropForeignKey(
                name: "FK_MediaForPost_Users_UserId",
                table: "MediaForPost");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MediaForPost",
                table: "MediaForPost");

            migrationBuilder.RenameTable(
                name: "MediaForPost",
                newName: "MediaAttachments");

            migrationBuilder.RenameIndex(
                name: "IX_MediaForPost_UserId",
                table: "MediaAttachments",
                newName: "IX_MediaAttachments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MediaForPost_PostId",
                table: "MediaAttachments",
                newName: "IX_MediaAttachments_PostId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MediaAttachments",
                table: "MediaAttachments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAttachments_Posts_PostId",
                table: "MediaAttachments",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAttachments_Users_UserId",
                table: "MediaAttachments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaAttachments_Posts_PostId",
                table: "MediaAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_MediaAttachments_Users_UserId",
                table: "MediaAttachments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MediaAttachments",
                table: "MediaAttachments");

            migrationBuilder.RenameTable(
                name: "MediaAttachments",
                newName: "MediaForPost");

            migrationBuilder.RenameIndex(
                name: "IX_MediaAttachments_UserId",
                table: "MediaForPost",
                newName: "IX_MediaForPost_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MediaAttachments_PostId",
                table: "MediaForPost",
                newName: "IX_MediaForPost_PostId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MediaForPost",
                table: "MediaForPost",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaForPost_Posts_PostId",
                table: "MediaForPost",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MediaForPost_Users_UserId",
                table: "MediaForPost",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
