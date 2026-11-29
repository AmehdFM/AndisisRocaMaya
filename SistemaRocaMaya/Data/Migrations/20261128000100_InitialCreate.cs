using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SistemaRocaMaya.Data.Migrations;

/*
Describe el esquema relacional inicial utilizado para almacenar información comercial.
Atributos:
Ninguno.
Métodos:
- Up: Crea tablas del esquema inicial.
- Down: Elimina tablas del esquema inicial.
*/
public partial class InitialCreate : Migration
{
    /* Crea tablas del esquema inicial. */
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Proveedor",
            columns: table => new
            {
                ProveedorID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProveedorCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Nombre = table.Column<string>(type: "TEXT", nullable: true),
                RTN = table.Column<string>(type: "TEXT", nullable: true),
                Telefono = table.Column<string>(type: "TEXT", nullable: true),
                Correo = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Proveedor", x => x.ProveedorID);
            });

        migrationBuilder.CreateTable(
            name: "Producto",
            columns: table => new
            {
                ProductoID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProductoCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Nombre = table.Column<string>(type: "TEXT", nullable: true),
                PrecioVenta = table.Column<decimal>(type: "REAL", nullable: true),
                Costo = table.Column<decimal>(type: "REAL", nullable: true),
                Cantidad = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Producto", x => x.ProductoID);
            });

        migrationBuilder.CreateTable(
            name: "FacturaCompra",
            columns: table => new
            {
                FacturaCompraID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProveedorID = table.Column<int>(type: "INTEGER", nullable: true),
                FacturaCompraCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Fecha = table.Column<DateTime>(type: "TEXT", nullable: true),
                TipoPago = table.Column<string>(type: "TEXT", nullable: true),
                Subtotal = table.Column<decimal>(type: "REAL", nullable: true),
                Impuesto = table.Column<decimal>(type: "REAL", nullable: true),
                Total = table.Column<decimal>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FacturaCompra", x => x.FacturaCompraID);
                table.ForeignKey(
                    name: "FK_FacturaCompra_Proveedor_ProveedorID",
                    column: x => x.ProveedorID,
                    principalTable: "Proveedor",
                    principalColumn: "ProveedorID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "FacturaCompraDetalle",
            columns: table => new
            {
                FacturaCompraDetalleID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FacturaCompraID = table.Column<int>(type: "INTEGER", nullable: true),
                ProductoID = table.Column<int>(type: "INTEGER", nullable: true),
                Cantidad = table.Column<int>(type: "INTEGER", nullable: true),
                CantidadDisponible = table.Column<int>(type: "INTEGER", nullable: true),
                CostoUnitario = table.Column<decimal>(type: "REAL", nullable: true),
                Impuesto = table.Column<decimal>(type: "REAL", nullable: true),
                Subtotal = table.Column<decimal>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FacturaCompraDetalle", x => x.FacturaCompraDetalleID);
                table.ForeignKey(
                    name: "FK_FacturaCompraDetalle_FacturaCompra_FacturaCompraID",
                    column: x => x.FacturaCompraID,
                    principalTable: "FacturaCompra",
                    principalColumn: "FacturaCompraID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_FacturaCompraDetalle_Producto_ProductoID",
                    column: x => x.ProductoID,
                    principalTable: "Producto",
                    principalColumn: "ProductoID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "Cliente",
            columns: table => new
            {
                ClienteID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ClienteCodigo = table.Column<string>(type: "TEXT", nullable: true),
                TipoCliente = table.Column<string>(type: "TEXT", nullable: true),
                Nombre = table.Column<string>(type: "TEXT", nullable: true),
                Identificacion = table.Column<string>(type: "TEXT", nullable: true),
                Telefono = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cliente", x => x.ClienteID);
            });

        migrationBuilder.CreateTable(
            name: "FacturaVenta",
            columns: table => new
            {
                FacturaVentaID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ClienteID = table.Column<int>(type: "INTEGER", nullable: true),
                FacturaVentaCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Fecha = table.Column<DateTime>(type: "TEXT", nullable: true),
                TipoPago = table.Column<string>(type: "TEXT", nullable: true),
                Subtotal = table.Column<decimal>(type: "REAL", nullable: true),
                Impuesto = table.Column<decimal>(type: "REAL", nullable: true),
                Total = table.Column<decimal>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FacturaVenta", x => x.FacturaVentaID);
                table.ForeignKey(
                    name: "FK_FacturaVenta_Cliente_ClienteID",
                    column: x => x.ClienteID,
                    principalTable: "Cliente",
                    principalColumn: "ClienteID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "Credito",
            columns: table => new
            {
                CreditoID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ClienteID = table.Column<int>(type: "INTEGER", nullable: true),
                FacturaVentaID = table.Column<int>(type: "INTEGER", nullable: true),
                CreditoCodigo = table.Column<string>(type: "TEXT", nullable: true),
                MontoCapital = table.Column<decimal>(type: "REAL", nullable: true),
                TasaInteres = table.Column<decimal>(type: "REAL", nullable: true),
                SaldoCapital = table.Column<decimal>(type: "REAL", nullable: true),
                SaldoInteres = table.Column<decimal>(type: "REAL", nullable: true),
                FechaInicio = table.Column<DateOnly>(type: "TEXT", nullable: true),
                FechaVencimiento = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Estado = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Credito", x => x.CreditoID);
                table.ForeignKey(
                    name: "FK_Credito_Cliente_ClienteID",
                    column: x => x.ClienteID,
                    principalTable: "Cliente",
                    principalColumn: "ClienteID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_Credito_FacturaVenta_FacturaVentaID",
                    column: x => x.FacturaVentaID,
                    principalTable: "FacturaVenta",
                    principalColumn: "FacturaVentaID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "AbonoCredito",
            columns: table => new
            {
                AbonoCreditoID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CreditoID = table.Column<int>(type: "INTEGER", nullable: true),
                Fecha = table.Column<DateTime>(type: "TEXT", nullable: true),
                MontoTotal = table.Column<decimal>(type: "REAL", nullable: true),
                AbonoInteres = table.Column<decimal>(type: "REAL", nullable: true),
                AbonoCapital = table.Column<decimal>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbonoCredito", x => x.AbonoCreditoID);
                table.ForeignKey(
                    name: "FK_AbonoCredito_Credito_CreditoID",
                    column: x => x.CreditoID,
                    principalTable: "Credito",
                    principalColumn: "CreditoID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "FacturaVentaDetalle",
            columns: table => new
            {
                FacturaVentaDetalleID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FacturaVentaID = table.Column<int>(type: "INTEGER", nullable: true),
                ProductoID = table.Column<int>(type: "INTEGER", nullable: true),
                Cantidad = table.Column<int>(type: "INTEGER", nullable: true),
                PrecioUnitario = table.Column<decimal>(type: "REAL", nullable: true),
                CostoUnitario = table.Column<decimal>(type: "REAL", nullable: true),
                Impuesto = table.Column<decimal>(type: "REAL", nullable: true),
                Subtotal = table.Column<decimal>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FacturaVentaDetalle", x => x.FacturaVentaDetalleID);
                table.ForeignKey(
                    name: "FK_FacturaVentaDetalle_FacturaVenta_FacturaVentaID",
                    column: x => x.FacturaVentaID,
                    principalTable: "FacturaVenta",
                    principalColumn: "FacturaVentaID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_FacturaVentaDetalle_Producto_ProductoID",
                    column: x => x.ProductoID,
                    principalTable: "Producto",
                    principalColumn: "ProductoID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "SesionCaja",
            columns: table => new
            {
                SesionCajaID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SesionCajaCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Fecha = table.Column<DateOnly>(type: "TEXT", nullable: true),
                HoraApertura = table.Column<TimeOnly>(type: "TEXT", nullable: true),
                HoraCierre = table.Column<TimeOnly>(type: "TEXT", nullable: true),
                MontoInicial = table.Column<decimal>(type: "REAL", nullable: true),
                TotalVentasContado = table.Column<decimal>(type: "REAL", nullable: true),
                TotalOtrosIngresos = table.Column<decimal>(type: "REAL", nullable: true),
                TotalEgresos = table.Column<decimal>(type: "REAL", nullable: true),
                MontoEsperado = table.Column<decimal>(type: "REAL", nullable: true),
                MontoRealContado = table.Column<decimal>(type: "REAL", nullable: true),
                Diferencia = table.Column<decimal>(type: "REAL", nullable: true),
                Estado = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SesionCaja", x => x.SesionCajaID);
            });

        migrationBuilder.CreateTable(
            name: "MovimientoCaja",
            columns: table => new
            {
                MovimientoCajaID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SesionCajaID = table.Column<int>(type: "INTEGER", nullable: true),
                FacturaVentaID = table.Column<int>(type: "INTEGER", nullable: true),
                AbonoCreditoID = table.Column<int>(type: "INTEGER", nullable: true),
                FacturaCompraID = table.Column<int>(type: "INTEGER", nullable: true),
                Fecha = table.Column<DateTime>(type: "TEXT", nullable: true),
                TipoMovimiento = table.Column<string>(type: "TEXT", nullable: true),
                Concepto = table.Column<string>(type: "TEXT", nullable: true),
                Monto = table.Column<decimal>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovimientoCaja", x => x.MovimientoCajaID);
                table.ForeignKey(
                    name: "FK_MovimientoCaja_SesionCaja_SesionCajaID",
                    column: x => x.SesionCajaID,
                    principalTable: "SesionCaja",
                    principalColumn: "SesionCajaID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_MovimientoCaja_FacturaVenta_FacturaVentaID",
                    column: x => x.FacturaVentaID,
                    principalTable: "FacturaVenta",
                    principalColumn: "FacturaVentaID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_MovimientoCaja_AbonoCredito_AbonoCreditoID",
                    column: x => x.AbonoCreditoID,
                    principalTable: "AbonoCredito",
                    principalColumn: "AbonoCreditoID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_MovimientoCaja_FacturaCompra_FacturaCompraID",
                    column: x => x.FacturaCompraID,
                    principalTable: "FacturaCompra",
                    principalColumn: "FacturaCompraID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "PeriodoContable",
            columns: table => new
            {
                PeriodoContableID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PeriodoContableCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Anio = table.Column<int>(type: "INTEGER", nullable: true),
                Mes = table.Column<int>(type: "INTEGER", nullable: true),
                FechaInicio = table.Column<DateOnly>(type: "TEXT", nullable: true),
                FechaFin = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Estado = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PeriodoContable", x => x.PeriodoContableID);
            });

        migrationBuilder.CreateTable(
            name: "CuentaContable",
            columns: table => new
            {
                CuentaContableID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CuentaPadreID = table.Column<int>(type: "INTEGER", nullable: true),
                CuentaContableCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Nombre = table.Column<string>(type: "TEXT", nullable: true),
                TipoCuenta = table.Column<string>(type: "TEXT", nullable: true),
                Naturaleza = table.Column<string>(type: "TEXT", nullable: true),
                EsCuentaSistema = table.Column<bool>(type: "INTEGER", nullable: true),
                Activa = table.Column<bool>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CuentaContable", x => x.CuentaContableID);
                table.ForeignKey(
                    name: "FK_CuentaContable_CuentaContable_CuentaPadreID",
                    column: x => x.CuentaPadreID,
                    principalTable: "CuentaContable",
                    principalColumn: "CuentaContableID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "AsientoContable",
            columns: table => new
            {
                AsientoContableID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PeriodoContableID = table.Column<int>(type: "INTEGER", nullable: true),
                FacturaVentaID = table.Column<int>(type: "INTEGER", nullable: true),
                FacturaCompraID = table.Column<int>(type: "INTEGER", nullable: true),
                AbonoCreditoID = table.Column<int>(type: "INTEGER", nullable: true),
                MovimientoCajaID = table.Column<int>(type: "INTEGER", nullable: true),
                AsientoContableCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Fecha = table.Column<DateTime>(type: "TEXT", nullable: true),
                Descripcion = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AsientoContable", x => x.AsientoContableID);
                table.ForeignKey(
                    name: "FK_AsientoContable_PeriodoContable_PeriodoContableID",
                    column: x => x.PeriodoContableID,
                    principalTable: "PeriodoContable",
                    principalColumn: "PeriodoContableID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_AsientoContable_FacturaVenta_FacturaVentaID",
                    column: x => x.FacturaVentaID,
                    principalTable: "FacturaVenta",
                    principalColumn: "FacturaVentaID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_AsientoContable_FacturaCompra_FacturaCompraID",
                    column: x => x.FacturaCompraID,
                    principalTable: "FacturaCompra",
                    principalColumn: "FacturaCompraID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_AsientoContable_AbonoCredito_AbonoCreditoID",
                    column: x => x.AbonoCreditoID,
                    principalTable: "AbonoCredito",
                    principalColumn: "AbonoCreditoID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_AsientoContable_MovimientoCaja_MovimientoCajaID",
                    column: x => x.MovimientoCajaID,
                    principalTable: "MovimientoCaja",
                    principalColumn: "MovimientoCajaID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "AsientoContableDetalle",
            columns: table => new
            {
                AsientoContableDetalleID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AsientoContableID = table.Column<int>(type: "INTEGER", nullable: true),
                CuentaContableID = table.Column<int>(type: "INTEGER", nullable: true),
                Debe = table.Column<decimal>(type: "REAL", nullable: true),
                Haber = table.Column<decimal>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AsientoContableDetalle", x => x.AsientoContableDetalleID);
                table.ForeignKey(
                    name: "FK_AsientoContableDetalle_AsientoContable_AsientoContableID",
                    column: x => x.AsientoContableID,
                    principalTable: "AsientoContable",
                    principalColumn: "AsientoContableID",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_AsientoContableDetalle_CuentaContable_CuentaContableID",
                    column: x => x.CuentaContableID,
                    principalTable: "CuentaContable",
                    principalColumn: "CuentaContableID",
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "Usuario",
            columns: table => new
            {
                UsuarioID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UsuarioCodigo = table.Column<string>(type: "TEXT", nullable: true),
                Nombre = table.Column<string>(type: "TEXT", nullable: true),
                NombreUsuario = table.Column<string>(type: "TEXT", nullable: true),
                ContrasenaHash = table.Column<string>(type: "TEXT", nullable: true),
                Activo = table.Column<bool>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuario", x => x.UsuarioID);
            });

        migrationBuilder.CreateTable(
            name: "Configuracion",
            columns: table => new
            {
                ConfiguracionID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                NombreEmpresa = table.Column<string>(type: "TEXT", nullable: true),
                RTN = table.Column<string>(type: "TEXT", nullable: true),
                Telefono = table.Column<string>(type: "TEXT", nullable: true),
                Direccion = table.Column<string>(type: "TEXT", nullable: true),
                PorcentajeISV = table.Column<decimal>(type: "REAL", nullable: true),
                TipoPeriodoContable = table.Column<string>(type: "TEXT", nullable: true),
                CodigoAccesoEmpleadoHash = table.Column<string>(type: "TEXT", nullable: true),
                PermitirEmpleadoAbrirCaja = table.Column<bool>(type: "INTEGER", nullable: true),
                PermitirEmpleadoCobrarCredito = table.Column<bool>(type: "INTEGER", nullable: true),
                CodigoAutorizacionOperacionHash = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Configuracion", x => x.ConfiguracionID);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FacturaCompra_ProveedorID",
            table: "FacturaCompra",
            column: "ProveedorID");

        migrationBuilder.CreateIndex(
            name: "IX_FacturaCompraDetalle_FacturaCompraID",
            table: "FacturaCompraDetalle",
            column: "FacturaCompraID");

        migrationBuilder.CreateIndex(
            name: "IX_FacturaCompraDetalle_ProductoID",
            table: "FacturaCompraDetalle",
            column: "ProductoID");

        migrationBuilder.CreateIndex(
            name: "IX_FacturaVenta_ClienteID",
            table: "FacturaVenta",
            column: "ClienteID");

        migrationBuilder.CreateIndex(
            name: "IX_Credito_ClienteID",
            table: "Credito",
            column: "ClienteID");

        migrationBuilder.CreateIndex(
            name: "IX_Credito_FacturaVentaID",
            table: "Credito",
            column: "FacturaVentaID",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AbonoCredito_CreditoID",
            table: "AbonoCredito",
            column: "CreditoID");

        migrationBuilder.CreateIndex(
            name: "IX_FacturaVentaDetalle_FacturaVentaID",
            table: "FacturaVentaDetalle",
            column: "FacturaVentaID");

        migrationBuilder.CreateIndex(
            name: "IX_FacturaVentaDetalle_ProductoID",
            table: "FacturaVentaDetalle",
            column: "ProductoID");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientoCaja_SesionCajaID",
            table: "MovimientoCaja",
            column: "SesionCajaID");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientoCaja_FacturaVentaID",
            table: "MovimientoCaja",
            column: "FacturaVentaID");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientoCaja_AbonoCreditoID",
            table: "MovimientoCaja",
            column: "AbonoCreditoID");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientoCaja_FacturaCompraID",
            table: "MovimientoCaja",
            column: "FacturaCompraID");

        migrationBuilder.CreateIndex(
            name: "IX_CuentaContable_CuentaPadreID",
            table: "CuentaContable",
            column: "CuentaPadreID");

        migrationBuilder.CreateIndex(
            name: "IX_AsientoContable_PeriodoContableID",
            table: "AsientoContable",
            column: "PeriodoContableID");

        migrationBuilder.CreateIndex(
            name: "IX_AsientoContable_FacturaVentaID",
            table: "AsientoContable",
            column: "FacturaVentaID");

        migrationBuilder.CreateIndex(
            name: "IX_AsientoContable_FacturaCompraID",
            table: "AsientoContable",
            column: "FacturaCompraID");

        migrationBuilder.CreateIndex(
            name: "IX_AsientoContable_AbonoCreditoID",
            table: "AsientoContable",
            column: "AbonoCreditoID");

        migrationBuilder.CreateIndex(
            name: "IX_AsientoContable_MovimientoCajaID",
            table: "AsientoContable",
            column: "MovimientoCajaID");

        migrationBuilder.CreateIndex(
            name: "IX_AsientoContableDetalle_AsientoContableID",
            table: "AsientoContableDetalle",
            column: "AsientoContableID");

        migrationBuilder.CreateIndex(
            name: "IX_AsientoContableDetalle_CuentaContableID",
            table: "AsientoContableDetalle",
            column: "CuentaContableID");
    }

    /* Elimina tablas del esquema inicial. */
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Configuracion");
        migrationBuilder.DropTable(name: "Usuario");
        migrationBuilder.DropTable(name: "AsientoContableDetalle");
        migrationBuilder.DropTable(name: "AsientoContable");
        migrationBuilder.DropTable(name: "CuentaContable");
        migrationBuilder.DropTable(name: "PeriodoContable");
        migrationBuilder.DropTable(name: "MovimientoCaja");
        migrationBuilder.DropTable(name: "SesionCaja");
        migrationBuilder.DropTable(name: "FacturaVentaDetalle");
        migrationBuilder.DropTable(name: "AbonoCredito");
        migrationBuilder.DropTable(name: "Credito");
        migrationBuilder.DropTable(name: "FacturaVenta");
        migrationBuilder.DropTable(name: "Cliente");
        migrationBuilder.DropTable(name: "FacturaCompraDetalle");
        migrationBuilder.DropTable(name: "FacturaCompra");
        migrationBuilder.DropTable(name: "Producto");
        migrationBuilder.DropTable(name: "Proveedor");
    }
}
