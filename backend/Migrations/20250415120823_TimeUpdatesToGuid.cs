using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class TimeUpdatesToGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Session_User_UserId",
                table: "Session");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_User_TempId",
                table: "User");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Favourites",
                table: "Favourites");

            migrationBuilder.DropIndex(
                name: "IX_Favourites_UserId",
                table: "Favourites");

            migrationBuilder.DropColumn(
                name: "TempId",
                table: "User");

            migrationBuilder.RenameTable(
                name: "Favourites",
                newName: "TaskMonthMappings");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Session",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<Guid>(
                name: "TaskId1",
                table: "TaskMonthMappings",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "TaskMonthMappings",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_TaskMonthMappings",
                table: "TaskMonthMappings",
                columns: new[] { "TaskId", "UserId", "Month", "Year" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskMonthMappings_TaskId1",
                table: "TaskMonthMappings",
                column: "TaskId1");

            migrationBuilder.CreateIndex(
                name: "IX_TaskMonthMappings_UserId1",
                table: "TaskMonthMappings",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Session_User_UserId",
                table: "Session",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskMonthMappings_Task_TaskId1",
                table: "TaskMonthMappings",
                column: "TaskId1",
                principalTable: "Task",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskMonthMappings_User_UserId1",
                table: "TaskMonthMappings",
                column: "UserId1",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Time_Task_TaskId",
                table: "Time",
                column: "TaskId",
                principalTable: "Task",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Time_User_UserId",
                table: "Time",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Session_User_UserId",
                table: "Session");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskMonthMappings_Task_TaskId1",
                table: "TaskMonthMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskMonthMappings_User_UserId1",
                table: "TaskMonthMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_Time_Task_TaskId",
                table: "Time");

            migrationBuilder.DropForeignKey(
                name: "FK_Time_User_UserId",
                table: "Time");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TaskMonthMappings",
                table: "TaskMonthMappings");

            migrationBuilder.DropIndex(
                name: "IX_TaskMonthMappings_TaskId1",
                table: "TaskMonthMappings");

            migrationBuilder.DropIndex(
                name: "IX_TaskMonthMappings_UserId1",
                table: "TaskMonthMappings");

            migrationBuilder.DropColumn(
                name: "TaskId1",
                table: "TaskMonthMappings");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "TaskMonthMappings");

            migrationBuilder.RenameTable(
                name: "TaskMonthMappings",
                newName: "Favourites");

            migrationBuilder.AddColumn<int>(
                name: "TempId",
                table: "User",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Session",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_User_TempId",
                table: "User",
                column: "TempId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Favourites",
                table: "Favourites",
                columns: new[] { "TaskId", "UserId", "Month", "Year" });

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId",
                table: "Favourites",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Session_User_UserId",
                table: "Session",
                column: "UserId",
                principalTable: "User",
                principalColumn: "TempId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
