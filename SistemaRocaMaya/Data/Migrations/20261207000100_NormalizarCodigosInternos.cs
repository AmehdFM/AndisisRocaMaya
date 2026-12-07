using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SistemaRocaMaya.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261207000100_NormalizarCodigosInternos")]
public sealed class NormalizarCodigosInternos : Migration
{
    private static readonly (string Tabla, string Mnemonico, string? Fecha)[] Series =
    [
        ("FacturaVenta", "VT", "Fecha"),
        ("FacturaCompra", "COM", "Fecha"),
        ("Cliente", "CLI", null),
        ("Proveedor", "PROV", null),
        ("Producto", "PROD", null),
        ("Credito", "CRE", "FechaInicio"),
        ("SesionCaja", "CAJA", "Fecha"),
        ("Usuario", "USR", null),
        ("PeriodoContable", "PER", "FechaInicio"),
        ("AsientoContable", "ASI", "Fecha")
    ];

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>("FolioExterno", "FacturaVenta", type: "TEXT", nullable: true);
        migrationBuilder.AddColumn<string>("FolioExterno", "FacturaCompra", type: "TEXT", nullable: true);
        ConservarFolios(migrationBuilder, "FacturaVenta", "VT", "VEN");
        ConservarFolios(migrationBuilder, "FacturaCompra", "COM", "COM");

        migrationBuilder.Sql("""
            CREATE TABLE "CodigosInternosAnteriores" (
                "Tabla" TEXT NOT NULL,
                "RegistroID" INTEGER NOT NULL,
                "CodigoAnterior" TEXT,
                "CodigoNuevo" TEXT NOT NULL,
                PRIMARY KEY ("Tabla", "RegistroID")
            );
            """);

        foreach (var (tabla, mnemonico, fecha) in Series)
            AgregarSerie(migrationBuilder, tabla, mnemonico, fecha);
    }

    internal static void AgregarSerie(MigrationBuilder migrationBuilder, string tabla, string mnemonico, string? fecha)
    {
        NormalizarSerie(migrationBuilder, tabla, mnemonico, fecha);
        migrationBuilder.CreateIndex($"IX_{tabla}_{tabla}Codigo", tabla, $"{tabla}Codigo", unique: true);

        var codigo = $"NEW.\"{tabla}Codigo\"";
        foreach (var evento in new[] { (Nombre: "insert", Sql: "INSERT"), (Nombre: "update", Sql: $"UPDATE OF \"{tabla}Codigo\"") })
            migrationBuilder.Sql($"""
                CREATE TRIGGER "CodigoInterno_{tabla}_{evento.Nombre}"
                BEFORE {evento.Sql} ON "{tabla}"
                WHEN {codigo} IS NULL OR NOT ({EsMensual(codigo, mnemonico, "[0]")})
                BEGIN
                    SELECT RAISE(ABORT, 'Código interno inválido en {tabla}.');
                END;
                """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var (tabla, _, _) in Series)
            QuitarSerie(migrationBuilder, tabla);

        foreach (var tabla in new[] { "FacturaVenta", "FacturaCompra" })
            migrationBuilder.Sql($"""
                UPDATE "{tabla}" SET "{tabla}Codigo" = "FolioExterno"
                WHERE "FolioExterno" IS NOT NULL;
                ALTER TABLE "{tabla}" DROP COLUMN "FolioExterno";
                """);

        migrationBuilder.Sql("""DROP TABLE "CodigosInternosAnteriores";""");
    }

    internal static void QuitarSerie(MigrationBuilder migrationBuilder, string tabla)
    {
        migrationBuilder.Sql($"""
            DROP TRIGGER "CodigoInterno_{tabla}_insert";
            DROP TRIGGER "CodigoInterno_{tabla}_update";
            """);
        migrationBuilder.DropIndex($"IX_{tabla}_{tabla}Codigo", tabla);
        migrationBuilder.Sql($"""
            UPDATE "{tabla}" AS registro
            SET "{tabla}Codigo" = anteriores."CodigoAnterior"
            FROM "CodigosInternosAnteriores" AS anteriores
            WHERE anteriores."Tabla" = '{tabla}' AND anteriores."RegistroID" = registro."{tabla}ID";
            """);
        migrationBuilder.Sql($"DELETE FROM \"CodigosInternosAnteriores\" WHERE \"Tabla\" = '{tabla}';");
    }

    private static string EsMensual(string codigo, string mnemonico, string digitoInicial = "[0-9]") =>
        $"""
        {codigo} GLOB '{mnemonico}[0-9][0-9][0-9][0-9]{digitoInicial}[0-9][0-9][0-9]'
        AND substr({codigo}, {mnemonico.Length + 1}, 2) BETWEEN '01' AND '12'
        """;

    private static void ConservarFolios(MigrationBuilder migrationBuilder, string tabla, string mnemonico, string prefijoGuids)
    {
        var codigo = $"""upper(trim("{tabla}Codigo"))""";
        var internoHistorico = mnemonico == "VT"
            ? $"""
               OR ({codigo} GLOB 'VT[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
                   AND COALESCE(date(
                       '20' || substr({codigo}, 3, 2) || '-' || substr({codigo}, 5, 2) || '-' || substr({codigo}, 7, 2),
                       '+0 days') = '20' || substr({codigo}, 3, 2) || '-' || substr({codigo}, 5, 2) || '-' || substr({codigo}, 7, 2), 0)
                   AND substr({codigo}, 9, 4) <> '0000')
               """
            : "";
        migrationBuilder.Sql($"""
            UPDATE "{tabla}" SET "FolioExterno" = trim("{tabla}Codigo")
            WHERE trim("{tabla}Codigo") <> ''
              AND NOT (({EsMensual(codigo, mnemonico)})
                OR (substr({codigo}, 1, 4) = '{prefijoGuids}-'
                    AND length({codigo}) = 36
                    AND substr({codigo}, 5) NOT GLOB '*[^0-9A-F]*')
                {internoHistorico});
            """);
    }

    private static void NormalizarSerie(MigrationBuilder migrationBuilder, string tabla, string mnemonico, string? fecha)
    {
        var indiceMes = mnemonico.Length + 1;
        var indiceNumero = indiceMes + 4;
        var mesRegistro = fecha is null ? "NULL" : $"""strftime('%m', "{fecha}") || substr(strftime('%Y', "{fecha}"), -2)""";
        migrationBuilder.Sql($"""
            CREATE TEMP TABLE plan_codigo_{tabla} (
                Id INTEGER PRIMARY KEY,
                Anterior TEXT,
                Nuevo TEXT UNIQUE CONSTRAINT "La serie mensual de {tabla} supera 1000 registros" CHECK (Nuevo IS NOT NULL)
            );

            INSERT INTO plan_codigo_{tabla} (Id, Anterior, Nuevo)
            WITH RECURSIVE Numeros(Numero) AS (
                SELECT 0 UNION ALL SELECT Numero + 1 FROM Numeros WHERE Numero < 999
            ),
            Registros AS (
                SELECT "{tabla}ID" AS Id, "{tabla}Codigo" AS Anterior,
                       upper(trim("{tabla}Codigo")) AS Normalizado,
                       COALESCE({mesRegistro},
                           CASE WHEN {EsMensual($"""upper(trim("{tabla}Codigo"))""", mnemonico)}
                                THEN substr(upper(trim("{tabla}Codigo")), {indiceMes}, 4) END,
                           strftime('%m', 'now', '-6 hours') || substr(strftime('%Y', 'now', '-6 hours'), -2)) AS Periodo
                FROM "{tabla}"
            ),
            Candidatos AS (
                SELECT Id, Periodo, CAST(substr(Normalizado, {indiceNumero}, 4) AS INTEGER) AS Numero,
                       row_number() OVER (PARTITION BY Periodo, Normalizado ORDER BY Id) AS Orden
                FROM Registros
                WHERE ({EsMensual("Normalizado", mnemonico, "[0]")}) AND substr(Normalizado, {indiceMes}, 4) = Periodo
            ),
            Reservados AS (
                SELECT Id, Periodo, Numero FROM Candidatos WHERE Orden = 1
            ),
            Pendientes AS (
                SELECT r.Id, r.Periodo, row_number() OVER (PARTITION BY r.Periodo ORDER BY r.Id) AS Orden
                FROM Registros AS r LEFT JOIN Reservados AS reservado ON reservado.Id = r.Id
                WHERE reservado.Id IS NULL
            ),
            Disponibles AS (
                SELECT p.Periodo, n.Numero, row_number() OVER (PARTITION BY p.Periodo ORDER BY n.Numero) AS Orden
                FROM (SELECT DISTINCT Periodo FROM Pendientes) AS p CROSS JOIN Numeros AS n
                LEFT JOIN Reservados AS r ON r.Periodo = p.Periodo AND r.Numero = n.Numero
                WHERE r.Id IS NULL
            )
            SELECT r.Id, r.Anterior,
                   CASE WHEN COALESCE(reservado.Numero, libre.Numero) IS NOT NULL
                        THEN '{mnemonico}' || r.Periodo || printf('%04d', COALESCE(reservado.Numero, libre.Numero))
                   END
            FROM Registros AS r
            LEFT JOIN Reservados AS reservado ON reservado.Id = r.Id
            LEFT JOIN Pendientes AS p ON p.Id = r.Id
            LEFT JOIN Disponibles AS libre ON libre.Periodo = p.Periodo AND libre.Orden = p.Orden;

            INSERT INTO "CodigosInternosAnteriores" ("Tabla", "RegistroID", "CodigoAnterior", "CodigoNuevo")
            SELECT '{tabla}', Id, Anterior, Nuevo FROM plan_codigo_{tabla} WHERE Anterior IS NOT Nuevo;

            UPDATE "{tabla}" AS registro
            SET "{tabla}Codigo" = plan.Nuevo
            FROM plan_codigo_{tabla} AS plan
            WHERE plan.Id = registro."{tabla}ID" AND registro."{tabla}Codigo" IS NOT plan.Nuevo;

            DROP TABLE plan_codigo_{tabla};
            """);
    }
}
