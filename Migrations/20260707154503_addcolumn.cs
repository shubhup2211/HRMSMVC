using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMSMVC.Migrations
{
    /// <inheritdoc />
    public partial class addcolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ModifyAt",
                table: "Roles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifyAt",
                table: "Designations",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModifyAt",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "ModifyAt",
                table: "Designations");
        }
    }
}
