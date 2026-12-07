using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SistemaRocaMaya.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261207000200_CodigosDeCuentasContables")]
public sealed class CodigosDeCuentasContables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>("ClavePlan", "CuentaContable", type: "TEXT", nullable: true);
        migrationBuilder.Sql("""UPDATE "CuentaContable" SET "ClavePlan" = "CuentaContableCodigo";""");
        NormalizarCodigosInternos.AgregarSerie(migrationBuilder, "CuentaContable", "CTA", fecha: null);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        NormalizarCodigosInternos.QuitarSerie(migrationBuilder, "CuentaContable");
        migrationBuilder.Sql("""
            UPDATE "CuentaContable" SET "CuentaContableCodigo" = "ClavePlan";
            ALTER TABLE "CuentaContable" DROP COLUMN "ClavePlan";
            """);
    }
}
