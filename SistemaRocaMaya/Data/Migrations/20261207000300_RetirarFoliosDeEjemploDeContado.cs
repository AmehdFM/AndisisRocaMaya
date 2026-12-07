using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SistemaRocaMaya.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261207000300_RetirarFoliosDeEjemploDeContado")]
public sealed class RetirarFoliosDeEjemploDeContado : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO "CodigosInternosAnteriores" ("Tabla", "RegistroID", "CodigoAnterior", "CodigoNuevo")
            SELECT 'FacturaVenta.FolioExterno', "FacturaVentaID", "FolioExterno", "FacturaVentaCodigo"
            FROM "FacturaVenta"
            WHERE "TipoPago" = 'Contado'
              AND upper(trim("FolioExterno")) GLOB 'VEN-RM[0-9][0-9]-VE[0-9]*'
              AND substr(trim("FolioExterno"), 12) NOT GLOB '*[^0-9]*';

            UPDATE "FacturaVenta" AS venta
            SET "FolioExterno" = NULL
            FROM "CodigosInternosAnteriores" AS anterior
            WHERE anterior."Tabla" = 'FacturaVenta.FolioExterno'
              AND anterior."RegistroID" = venta."FacturaVentaID";
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE "FacturaVenta" AS venta
            SET "FolioExterno" = anterior."CodigoAnterior"
            FROM "CodigosInternosAnteriores" AS anterior
            WHERE anterior."Tabla" = 'FacturaVenta.FolioExterno'
              AND anterior."RegistroID" = venta."FacturaVentaID"
              AND anterior."CodigoNuevo" = venta."FacturaVentaCodigo"
              AND venta."FolioExterno" IS NULL;

            DELETE FROM "CodigosInternosAnteriores" WHERE "Tabla" = 'FacturaVenta.FolioExterno';
            """);
    }
}
