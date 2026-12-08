using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SistemaRocaMaya.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261208000100_AjusteContableDeCierreCaja")]
public sealed class AjusteContableDeCierreCaja : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // An inline foreign key avoids rebuilding the table and losing its code validation triggers.
        migrationBuilder.Sql("""
            ALTER TABLE "AsientoContable" ADD COLUMN "SesionCajaID" INTEGER REFERENCES "SesionCaja" ("SesionCajaID");
            """);
        migrationBuilder.CreateIndex("IX_AsientoContable_SesionCajaID", "AsientoContable", "SesionCajaID", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("IX_AsientoContable_SesionCajaID", "AsientoContable");
        migrationBuilder.Sql("""
            ALTER TABLE "AsientoContable" DROP COLUMN "SesionCajaID";
            UPDATE "SesionCaja" SET "Estado" = 'Cerrada' WHERE "Estado" IN ('Cerrada con Faltante', 'Cerrada con Sobrante');
            """);
    }
}
