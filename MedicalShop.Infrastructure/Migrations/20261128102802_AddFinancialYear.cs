using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalShop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancialYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinancialYear",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsClose = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialYear", x => x.Id);
                    table.CheckConstraint("CK_FinancialYear_ActivateNotClose", "[IsActive]= 0 OR [IsClose]= 0");
                    table.CheckConstraint("CK_FinancialYear_DateRange", "[EndDate]> [StartDate]");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinancialYear_IsActive",
                table: "FinancialYear",
                column: "IsActive",
                unique: true,
                filter: "[IsActive]= 1");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialYear_Name",
                table: "FinancialYear",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinancialYear");
        }
    }
}
