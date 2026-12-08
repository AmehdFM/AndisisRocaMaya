using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace SistemaRocaMaya.Data.Migrations;

/*
Conserva representación del esquema persistente para comparar futuras migraciones relacionales.
Atributos:
Ninguno.
Métodos:
- BuildModel: Describe esquema persistido como referencia.
*/
[DbContext(typeof(AppDbContext))]
public class AppDbContextModelSnapshot : ModelSnapshot
{
    /* Describe esquema persistido como referencia. */
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.32");

        modelBuilder.Entity("SistemaRocaMaya.Models.IndicadoresMes", entity =>
        {
            entity.Property<DateOnly>("Mes").HasColumnType("TEXT");
            entity.Property<string>("Valores").IsRequired().HasColumnType("TEXT");
            entity.HasKey("Mes");
            entity.ToTable("IndicadoresMes");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Proveedor", entity =>
        {
            entity.Property<int>("ProveedorID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<string?>("ProveedorCodigo")
                .HasColumnType("TEXT");

            entity.Property<string?>("Nombre")
                .HasColumnType("TEXT");

            entity.Property<string?>("RTN")
                .HasColumnType("TEXT");

            entity.Property<string?>("Telefono")
                .HasColumnType("TEXT");

            entity.Property<string?>("Correo")
                .HasColumnType("TEXT");

            entity.HasKey("ProveedorID");

            entity.HasIndex("ProveedorCodigo").IsUnique();
            entity.ToTable("Proveedor");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Producto", entity =>
        {
            entity.Property<int>("ProductoID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<string?>("ProductoCodigo")
                .HasColumnType("TEXT");

            entity.Property<string?>("Nombre")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("PrecioVenta")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Costo")
                .HasColumnType("REAL");

            entity.Property<int?>("Cantidad")
                .HasColumnType("INTEGER");

            entity.Property<int?>("ProveedorID").HasColumnType("INTEGER");

            entity.HasKey("ProductoID");

            entity.HasIndex("ProductoCodigo").IsUnique();
            entity.HasIndex("ProveedorID");
            entity.ToTable("Producto");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaCompra", entity =>
        {
            entity.Property<int>("FacturaCompraID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("ProveedorID")
                .HasColumnType("INTEGER");

            entity.Property<string?>("FacturaCompraCodigo")
                .HasColumnType("TEXT");

            entity.Property<string?>("FolioExterno").HasColumnType("TEXT");

            entity.Property<DateTime?>("Fecha")
                .HasColumnType("TEXT");

            entity.Property<string>("TipoPago")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("Subtotal")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Impuesto")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Total")
                .HasColumnType("REAL");

            entity.HasKey("FacturaCompraID");

            entity.HasIndex("FacturaCompraCodigo").IsUnique();
            entity.HasIndex("ProveedorID");
            entity.ToTable("FacturaCompra");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaCompraDetalle", entity =>
        {
            entity.Property<int>("FacturaCompraDetalleID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("FacturaCompraID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("ProductoID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("Cantidad")
                .HasColumnType("INTEGER");

            entity.Property<int?>("CantidadDisponible")
                .HasColumnType("INTEGER");

            entity.Property<decimal?>("CostoUnitario")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Impuesto")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Subtotal")
                .HasColumnType("REAL");

            entity.HasKey("FacturaCompraDetalleID");
            entity.HasIndex("FacturaCompraID");
            entity.HasIndex("ProductoID");
            entity.ToTable("FacturaCompraDetalle");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Cliente", entity =>
        {
            entity.Property<int>("ClienteID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<string?>("ClienteCodigo")
                .HasColumnType("TEXT");

            entity.Property<string>("TipoCliente")
                .HasColumnType("TEXT");

            entity.Property<string?>("Nombre")
                .HasColumnType("TEXT");

            entity.Property<string?>("Identificacion")
                .HasColumnType("TEXT");

            entity.Property<string?>("Telefono")
                .HasColumnType("TEXT");

            entity.HasKey("ClienteID");

            entity.HasIndex("ClienteCodigo").IsUnique();
            entity.ToTable("Cliente");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaVenta", entity =>
        {
            entity.Property<int>("FacturaVentaID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("ClienteID")
                .HasColumnType("INTEGER");

            entity.Property<string?>("FacturaVentaCodigo")
                .HasColumnType("TEXT");

            entity.Property<string?>("FolioExterno").HasColumnType("TEXT");

            entity.Property<DateTime?>("Fecha")
                .HasColumnType("TEXT");

            entity.Property<string>("TipoPago")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("Subtotal")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Impuesto")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Total")
                .HasColumnType("REAL");

            entity.HasKey("FacturaVentaID");

            entity.HasIndex("FacturaVentaCodigo").IsUnique();
            entity.HasIndex("ClienteID");
            entity.ToTable("FacturaVenta");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Credito", entity =>
        {
            entity.Property<int>("CreditoID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("ClienteID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("FacturaVentaID")
                .HasColumnType("INTEGER");

            entity.Property<string?>("CreditoCodigo")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("MontoCapital")
                .HasColumnType("REAL");

            entity.Property<decimal?>("TasaInteres")
                .HasColumnType("REAL");

            entity.Property<decimal?>("SaldoCapital")
                .HasColumnType("REAL");

            entity.Property<decimal?>("SaldoInteres")
                .HasColumnType("REAL");

            entity.Property<DateOnly?>("FechaInicio")
                .HasColumnType("TEXT");

            entity.Property<DateOnly?>("FechaVencimiento")
                .HasColumnType("TEXT");

            entity.Property<string>("Estado")
                .HasColumnType("TEXT");

            entity.HasKey("CreditoID");

            entity.HasIndex("CreditoCodigo").IsUnique();
            entity.HasIndex("ClienteID");
            entity.HasIndex("FacturaVentaID").IsUnique();
            entity.ToTable("Credito");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.AbonoCredito", entity =>
        {
            entity.Property<int>("AbonoCreditoID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("CreditoID")
                .HasColumnType("INTEGER");

            entity.Property<DateTime?>("Fecha")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("MontoTotal")
                .HasColumnType("REAL");

            entity.Property<decimal?>("AbonoInteres")
                .HasColumnType("REAL");

            entity.Property<decimal?>("AbonoCapital")
                .HasColumnType("REAL");

            entity.HasKey("AbonoCreditoID");
            entity.HasIndex("CreditoID");
            entity.ToTable("AbonoCredito");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaVentaDetalle", entity =>
        {
            entity.Property<int>("FacturaVentaDetalleID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("FacturaVentaID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("ProductoID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("Cantidad")
                .HasColumnType("INTEGER");

            entity.Property<decimal?>("PrecioUnitario")
                .HasColumnType("REAL");

            entity.Property<decimal?>("CostoUnitario")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Impuesto")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Subtotal")
                .HasColumnType("REAL");

            entity.HasKey("FacturaVentaDetalleID");
            entity.HasIndex("FacturaVentaID");
            entity.HasIndex("ProductoID");
            entity.ToTable("FacturaVentaDetalle");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.SesionCaja", entity =>
        {
            entity.Property<int>("SesionCajaID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<string?>("SesionCajaCodigo")
                .HasColumnType("TEXT");

            entity.Property<DateOnly?>("Fecha")
                .HasColumnType("TEXT");

            entity.Property<TimeOnly?>("HoraApertura")
                .HasColumnType("TEXT");

            entity.Property<TimeOnly?>("HoraCierre")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("MontoInicial")
                .HasColumnType("REAL");

            entity.Property<decimal?>("TotalVentasContado")
                .HasColumnType("REAL");

            entity.Property<decimal?>("TotalOtrosIngresos")
                .HasColumnType("REAL");

            entity.Property<decimal?>("TotalEgresos")
                .HasColumnType("REAL");

            entity.Property<decimal?>("MontoEsperado")
                .HasColumnType("REAL");

            entity.Property<decimal?>("MontoRealContado")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Diferencia")
                .HasColumnType("REAL");

            entity.Property<string>("Estado")
                .HasColumnType("TEXT");

            entity.HasKey("SesionCajaID");

            entity.HasIndex("SesionCajaCodigo").IsUnique();
            entity.ToTable("SesionCaja");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.MovimientoCaja", entity =>
        {
            entity.Property<int>("MovimientoCajaID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("SesionCajaID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("FacturaVentaID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("AbonoCreditoID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("FacturaCompraID")
                .HasColumnType("INTEGER");

            entity.Property<DateTime?>("Fecha")
                .HasColumnType("TEXT");

            entity.Property<string>("TipoMovimiento")
                .HasColumnType("TEXT");

            entity.Property<string?>("Concepto")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("Monto")
                .HasColumnType("REAL");

            entity.HasKey("MovimientoCajaID");
            entity.HasIndex("SesionCajaID");
            entity.HasIndex("FacturaVentaID");
            entity.HasIndex("AbonoCreditoID");
            entity.HasIndex("FacturaCompraID");
            entity.ToTable("MovimientoCaja");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.PeriodoContable", entity =>
        {
            entity.Property<int>("PeriodoContableID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<string?>("PeriodoContableCodigo")
                .HasColumnType("TEXT");

            entity.Property<int?>("Anio")
                .HasColumnType("INTEGER");

            entity.Property<int?>("Mes")
                .HasColumnType("INTEGER");

            entity.Property<DateOnly?>("FechaInicio")
                .HasColumnType("TEXT");

            entity.Property<DateOnly?>("FechaFin")
                .HasColumnType("TEXT");

            entity.Property<string>("Estado")
                .HasColumnType("TEXT");

            entity.HasKey("PeriodoContableID");

            entity.HasIndex("PeriodoContableCodigo").IsUnique();
            entity.ToTable("PeriodoContable");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.CuentaContable", entity =>
        {
            entity.Property<int>("CuentaContableID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("CuentaPadreID")
                .HasColumnType("INTEGER");

            entity.Property<string?>("CuentaContableCodigo")
                .HasColumnType("TEXT");

            entity.Property<string?>("ClavePlan")
                .HasColumnType("TEXT");

            entity.Property<string?>("Nombre")
                .HasColumnType("TEXT");

            entity.Property<string>("TipoCuenta")
                .HasColumnType("TEXT");

            entity.Property<string>("Naturaleza")
                .HasColumnType("TEXT");

            entity.Property<bool?>("EsCuentaSistema")
                .HasColumnType("INTEGER");

            entity.Property<bool?>("Activa")
                .HasColumnType("INTEGER");

            entity.HasKey("CuentaContableID");
            entity.HasIndex("CuentaContableCodigo").IsUnique();
            entity.HasIndex("CuentaPadreID");
            entity.ToTable("CuentaContable");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.AsientoContable", entity =>
        {
            entity.Property<int>("AsientoContableID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("PeriodoContableID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("FacturaVentaID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("FacturaCompraID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("AbonoCreditoID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("MovimientoCajaID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("SesionCajaID")
                .HasColumnType("INTEGER");

            entity.Property<string?>("AsientoContableCodigo")
                .HasColumnType("TEXT");

            entity.Property<DateTime?>("Fecha")
                .HasColumnType("TEXT");

            entity.Property<string?>("Descripcion")
                .HasColumnType("TEXT");

            entity.HasKey("AsientoContableID");

            entity.HasIndex("AsientoContableCodigo").IsUnique();
            entity.HasIndex("PeriodoContableID");
            entity.HasIndex("FacturaVentaID");
            entity.HasIndex("FacturaCompraID");
            entity.HasIndex("AbonoCreditoID");
            entity.HasIndex("MovimientoCajaID");
            entity.HasIndex("SesionCajaID").IsUnique();
            entity.ToTable("AsientoContable");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.AsientoContableDetalle", entity =>
        {
            entity.Property<int>("AsientoContableDetalleID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<int?>("AsientoContableID")
                .HasColumnType("INTEGER");

            entity.Property<int?>("CuentaContableID")
                .HasColumnType("INTEGER");

            entity.Property<decimal?>("Debe")
                .HasColumnType("REAL");

            entity.Property<decimal?>("Haber")
                .HasColumnType("REAL");

            entity.HasKey("AsientoContableDetalleID");
            entity.HasIndex("AsientoContableID");
            entity.HasIndex("CuentaContableID");
            entity.ToTable("AsientoContableDetalle");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Usuario", entity =>
        {
            entity.Property<int>("UsuarioID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<string?>("UsuarioCodigo")
                .HasColumnType("TEXT");

            entity.Property<string?>("Nombre")
                .HasColumnType("TEXT");

            entity.Property<string?>("NombreUsuario")
                .HasColumnType("TEXT");

            entity.Property<string?>("ContrasenaHash")
                .HasColumnType("TEXT");

            entity.Property<bool?>("Activo")
                .HasColumnType("INTEGER");

            entity.HasKey("UsuarioID");

            entity.HasIndex("UsuarioCodigo").IsUnique();
            entity.ToTable("Usuario");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Configuracion", entity =>
        {
            entity.Property<int>("ConfiguracionID")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            entity.Property<string?>("NombreEmpresa")
                .HasColumnType("TEXT");

            entity.Property<string?>("RTN")
                .HasColumnType("TEXT");

            entity.Property<string?>("Telefono")
                .HasColumnType("TEXT");

            entity.Property<string?>("Direccion")
                .HasColumnType("TEXT");

            entity.Property<decimal?>("PorcentajeISV")
                .HasColumnType("REAL");

            entity.Property<string>("TipoPeriodoContable")
                .HasColumnType("TEXT");

            entity.Property<string?>("CodigoAccesoEmpleadoHash")
                .HasColumnType("TEXT");

            entity.Property<bool?>("PermitirEmpleadoAbrirCaja")
                .HasColumnType("INTEGER");

            entity.Property<bool?>("PermitirEmpleadoCobrarCredito")
                .HasColumnType("INTEGER");

            entity.Property<string?>("CodigoAutorizacionOperacionHash")
                .HasColumnType("TEXT");

            entity.HasKey("ConfiguracionID");
            entity.ToTable("Configuracion");
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Producto", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.Proveedor", null)
                .WithMany()
                .HasForeignKey("ProveedorID")
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaCompra", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.Proveedor", null)
                .WithMany()
                .HasForeignKey("ProveedorID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaCompraDetalle", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.FacturaCompra", null)
                .WithMany()
                .HasForeignKey("FacturaCompraID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.Producto", null)
                .WithMany()
                .HasForeignKey("ProductoID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaVenta", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.Cliente", null)
                .WithMany()
                .HasForeignKey("ClienteID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.Credito", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.Cliente", null)
                .WithMany()
                .HasForeignKey("ClienteID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.FacturaVenta", null)
                .WithOne()
                .HasForeignKey("SistemaRocaMaya.Models.Credito", "FacturaVentaID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.AbonoCredito", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.Credito", null)
                .WithMany()
                .HasForeignKey("CreditoID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.FacturaVentaDetalle", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.FacturaVenta", null)
                .WithMany()
                .HasForeignKey("FacturaVentaID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.Producto", null)
                .WithMany()
                .HasForeignKey("ProductoID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.MovimientoCaja", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.SesionCaja", null)
                .WithMany()
                .HasForeignKey("SesionCajaID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.FacturaVenta", null)
                .WithMany()
                .HasForeignKey("FacturaVentaID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.AbonoCredito", null)
                .WithMany()
                .HasForeignKey("AbonoCreditoID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.FacturaCompra", null)
                .WithMany()
                .HasForeignKey("FacturaCompraID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.CuentaContable", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.CuentaContable", null)
                .WithMany()
                .HasForeignKey("CuentaPadreID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.AsientoContable", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.PeriodoContable", null)
                .WithMany()
                .HasForeignKey("PeriodoContableID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.FacturaVenta", null)
                .WithMany()
                .HasForeignKey("FacturaVentaID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.FacturaCompra", null)
                .WithMany()
                .HasForeignKey("FacturaCompraID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.AbonoCredito", null)
                .WithMany()
                .HasForeignKey("AbonoCreditoID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.MovimientoCaja", null)
                .WithMany()
                .HasForeignKey("MovimientoCajaID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.SesionCaja", null)
                .WithMany()
                .HasForeignKey("SesionCajaID")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity("SistemaRocaMaya.Models.AsientoContableDetalle", entity =>
        {
            entity.HasOne("SistemaRocaMaya.Models.AsientoContable", null)
                .WithMany()
                .HasForeignKey("AsientoContableID")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne("SistemaRocaMaya.Models.CuentaContable", null)
                .WithMany()
                .HasForeignKey("CuentaContableID")
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
