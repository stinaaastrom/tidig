using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
	/// <inheritdoc />
	public partial class Assignments : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AlterColumn<int>(
				name: "Value",
				table: "Logs",
				type: "INTEGER",
				nullable: true,
				oldClrType: typeof(int),
				oldType: "INTEGER"
			);

			migrationBuilder.CreateTable(
				name: "Assignments",
				columns: table => new
				{
					Id = table
						.Column<int>(type: "INTEGER", nullable: false)
						.Annotation("Sqlite:Autoincrement", true),
					GroupId = table.Column<string>(type: "TEXT", nullable: false),
					Activity = table.Column<string>(type: "TEXT", nullable: false),
					Name = table.Column<string>(type: "TEXT", nullable: false),
					StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
					EndDate = table.Column<DateTime>(type: "TEXT", nullable: true),
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Assignments", x => x.Id);
				}
			);
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(name: "Assignments");

			migrationBuilder.AlterColumn<int>(
				name: "Value",
				table: "Logs",
				type: "INTEGER",
				nullable: false,
				defaultValue: 0,
				oldClrType: typeof(int),
				oldType: "INTEGER",
				oldNullable: true
			);
		}
	}
}
