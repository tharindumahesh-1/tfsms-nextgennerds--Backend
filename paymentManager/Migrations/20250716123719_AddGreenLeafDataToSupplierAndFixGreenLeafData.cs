using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace paymentManager.Migrations
{
    /// <inheritdoc />
    public partial class AddGreenLeafDataToSupplierAndFixGreenLeafData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SourceId",
                table: "PaymentHistory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceType",
                table: "PaymentHistory",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SupplierTotalPaymentRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RecordDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierTotalPaymentRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierTotalPaymentRecords_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentHistory_ActionDate",
                table: "PaymentHistory",
                column: "ActionDate");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentHistory_SourceType",
                table: "PaymentHistory",
                column: "SourceType");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierTotalPaymentRecord_RecordDate",
                table: "SupplierTotalPaymentRecords",
                column: "RecordDate");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierTotalPaymentRecord_Status",
                table: "SupplierTotalPaymentRecords",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierTotalPaymentRecord_SupplierId",
                table: "SupplierTotalPaymentRecords",
                column: "SupplierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupplierTotalPaymentRecords");

            migrationBuilder.DropIndex(
                name: "IX_PaymentHistory_ActionDate",
                table: "PaymentHistory");

            migrationBuilder.DropIndex(
                name: "IX_PaymentHistory_SourceType",
                table: "PaymentHistory");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "PaymentHistory");

            migrationBuilder.DropColumn(
                name: "SourceType",
                table: "PaymentHistory");
        }
    }
}
