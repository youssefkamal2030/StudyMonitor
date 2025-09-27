using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyMonitor.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Files_Folders_FoldersId",
                table: "Files");

            migrationBuilder.DropForeignKey(
                name: "FK_Videos_Folders_FoldersId",
                table: "Videos");

            migrationBuilder.DropIndex(
                name: "IX_Files_FoldersId",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "FoldersId",
                table: "Files");

            migrationBuilder.RenameColumn(
                name: "FoldersId",
                table: "Videos",
                newName: "FolderId");

            migrationBuilder.RenameIndex(
                name: "IX_Videos_FoldersId",
                table: "Videos",
                newName: "IX_Videos_FolderId");

            migrationBuilder.RenameColumn(
                name: "Path",
                table: "Files",
                newName: "Type");

            migrationBuilder.AddColumn<Guid>(
                name: "FolderId",
                table: "Files",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Files",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Size",
                table: "Files",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Files_FolderId",
                table: "Files",
                column: "FolderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Files_Folders_FolderId",
                table: "Files",
                column: "FolderId",
                principalTable: "Folders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Videos_Folders_FolderId",
                table: "Videos",
                column: "FolderId",
                principalTable: "Folders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Files_Folders_FolderId",
                table: "Files");

            migrationBuilder.DropForeignKey(
                name: "FK_Videos_Folders_FolderId",
                table: "Videos");

            migrationBuilder.DropIndex(
                name: "IX_Files_FolderId",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "FolderId",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "Size",
                table: "Files");

            migrationBuilder.RenameColumn(
                name: "FolderId",
                table: "Videos",
                newName: "FoldersId");

            migrationBuilder.RenameIndex(
                name: "IX_Videos_FolderId",
                table: "Videos",
                newName: "IX_Videos_FoldersId");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Files",
                newName: "Path");

            migrationBuilder.AddColumn<Guid>(
                name: "FoldersId",
                table: "Files",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Files_FoldersId",
                table: "Files",
                column: "FoldersId");

            migrationBuilder.AddForeignKey(
                name: "FK_Files_Folders_FoldersId",
                table: "Files",
                column: "FoldersId",
                principalTable: "Folders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Videos_Folders_FoldersId",
                table: "Videos",
                column: "FoldersId",
                principalTable: "Folders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
