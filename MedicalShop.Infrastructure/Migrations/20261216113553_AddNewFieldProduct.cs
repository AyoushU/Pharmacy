using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalShop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PackFormat",
                table: "ProductUnitConversion",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Strength",
                table: "Products",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.Sql(@"
    UPDATE ProductUnitConversion
    SET PackFormat = CASE
        WHEN ConversionFactor = 1 THEN '1*1'
        WHEN ConversionFactor = 10 THEN '1*10'
        ELSE '1*1'
    END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PackFormat",
                table: "ProductUnitConversion");

            migrationBuilder.DropColumn(
                name: "Strength",
                table: "Products");
        }
    }
}
