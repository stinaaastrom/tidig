using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Log");

            migrationBuilder.DropIndex(
                name: "IX_User_LiU_ID",
                table: "User");

            migrationBuilder.DropColumn(
                name: "AccessToken",
                table: "User");

            migrationBuilder.DropColumn(
                name: "LiU_ID",
                table: "User");

            migrationBuilder.RenameColumn(
                name: "RefreshToken",
                table: "User",
                newName: "LiuId");

            migrationBuilder.CreateIndex(
                name: "IX_User_LiuId",
                table: "User",
                column: "LiuId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_User_LiuId",
                table: "User");

            migrationBuilder.RenameColumn(
                name: "LiuId",
                table: "User",
                newName: "RefreshToken");

            migrationBuilder.AddColumn<string>(
                name: "AccessToken",
                table: "User",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LiU_ID",
                table: "User",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Value = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Log", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_LiU_ID",
                table: "User",
                column: "LiU_ID",
                unique: true);
        }
    }
}
