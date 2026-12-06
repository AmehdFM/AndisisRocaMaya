using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SistemaRocaMaya.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261206000100_AddMonthlyIndicators")]
public sealed class AddMonthlyIndicators : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "IndicadoresMes",
            columns: table => new
            {
                Mes = table.Column<DateOnly>(type: "TEXT", nullable: false),
                Valores = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_IndicadoresMes", row => row.Mes));
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("IndicadoresMes");
}
