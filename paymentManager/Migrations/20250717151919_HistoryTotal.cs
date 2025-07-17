using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace paymentManager.Migrations
{
    /// <inheritdoc />
    public partial class HistoryTotal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdvanceDeduction",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "DebtDeduction",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ActionBy",
                table: "PaymentHistory");

            migrationBuilder.AlterColumn<int>(
                name: "PaymentId",
                table: "PaymentHistory",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentHistory_SupplierId",
                table: "PaymentHistory",
                column: "SupplierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PaymentHistory_SupplierId",
                table: "PaymentHistory");

            migrationBuilder.AddColumn<decimal>(
                name: "AdvanceDeduction",
                table: "Payments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DebtDeduction",
                table: "Payments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "PaymentId",
                table: "PaymentHistory",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActionBy",
                table: "PaymentHistory",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
