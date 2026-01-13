using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Managament.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDeleteStoreUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "storeUsers",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "storeUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "storeUsers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "storeUsers");
        }
    }
}
