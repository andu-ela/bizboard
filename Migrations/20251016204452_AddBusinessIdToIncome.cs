using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finlab.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessIdToIncome : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PaymentMethod",
                table: "Incomes",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BusinessId",
                table: "Incomes",
                type: "integer",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_ReferenceNumber",
                table: "Incomes",
                column: "ReferenceNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_PosOrders_ReferenceNumber",
                table: "Incomes",
                column: "ReferenceNumber",
                principalTable: "PosOrders",
                principalColumn: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_PosOrders_ReferenceNumber",
                table: "Incomes");

            migrationBuilder.DropIndex(
                name: "IX_Incomes_ReferenceNumber",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "Incomes");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMethod",
                table: "Incomes",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
