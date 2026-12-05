using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SistemaRocaMaya.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261205000100_AddProductSupplier")]
public sealed class AddProductSupplier : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // SQLite can add a nullable foreign key without rebuilding the existing product table.
        migrationBuilder.Sql("""
            ALTER TABLE "Producto" ADD COLUMN "ProveedorID" INTEGER
                REFERENCES "Proveedor" ("ProveedorID") ON DELETE SET NULL;
            """);
        migrationBuilder.CreateIndex("IX_Producto_ProveedorID", "Producto", "ProveedorID");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("IX_Producto_ProveedorID", "Producto");
        migrationBuilder.Sql("""ALTER TABLE "Producto" DROP COLUMN "ProveedorID";""");
    }
}
