using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace paymentManager.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Weight",
                table: "GreenLeafData");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Suppliers",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "LeafWeight",
                table: "Payments",
                newName: "NormalTeaLeafWeight");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Suppliers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "GoldenTipTeaLeafWeight",
                table: "Payments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "GreenLeafData",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "GoldenTipTeaLeafWeight",
                table: "GreenLeafData",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NormalTeaLeafWeight",
                table: "GreenLeafData",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "GoldenTipTeaLeafWeight",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "GreenLeafData");

            migrationBuilder.DropColumn(
                name: "GoldenTipTeaLeafWeight",
                table: "GreenLeafData");

            migrationBuilder.DropColumn(
                name: "NormalTeaLeafWeight",
                table: "GreenLeafData");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Suppliers",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "NormalTeaLeafWeight",
                table: "Payments",
                newName: "LeafWeight");

            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "GreenLeafData",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
