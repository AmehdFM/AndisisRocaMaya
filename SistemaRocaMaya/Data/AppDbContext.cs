using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Data;

/*
Configura persistencia relacional, entidades, conversiones y relaciones comerciales mediante SQLite.
Atributos:
- Proveedor: Expone proveedores persistidos para consultas.
- Producto: Expone productos persistidos para consultas.
- FacturaCompra: Expone facturas de compras persistidas.
- FacturaCompraDetalle: Expone detalles de compras persistidos.
- Cliente: Expone clientes persistidos para consultas.
- FacturaVenta: Expone facturas de ventas persistidas.
- Credito: Expone créditos persistidos para consultas.
- AbonoCredito: Expone abonos crediticios para consultas.
- FacturaVentaDetalle: Expone detalles de ventas persistidos.
- SesionCaja: Expone sesiones de caja persistidas.
- MovimientoCaja: Expone movimientos de caja persistidos.
- PeriodoContable: Expone períodos contables para consultas.
- CuentaContable: Expone cuentas contables para consultas.
- AsientoContable: Expone asientos contables para consultas.
- AsientoContableDetalle: Expone detalles de asientos persistidos.
- Usuario: Expone usuarios persistidos para consultas.
- Configuracion: Expone configuraciones persistidas para consultas.
Métodos:
- AppDbContext: Inicializa contexto con opciones recibidas.
- OnConfiguring: Configura conexión SQLite cuando falta.
- OnModelCreating: Configura tablas, conversiones y relaciones.
*/
public class AppDbContext : DbContext
{
    /* Inicializa contexto con opciones recibidas. */
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Proveedor> Proveedor => Set<Proveedor>();
    public DbSet<Producto> Producto => Set<Producto>();
    public DbSet<FacturaCompra> FacturaCompra => Set<FacturaCompra>();
    public DbSet<FacturaCompraDetalle> FacturaCompraDetalle => Set<FacturaCompraDetalle>();
    public DbSet<Cliente> Cliente => Set<Cliente>();
    public DbSet<FacturaVenta> FacturaVenta => Set<FacturaVenta>();
    public DbSet<Credito> Credito => Set<Credito>();
    public DbSet<AbonoCredito> AbonoCredito => Set<AbonoCredito>();
    public DbSet<FacturaVentaDetalle> FacturaVentaDetalle => Set<FacturaVentaDetalle>();
    public DbSet<SesionCaja> SesionCaja => Set<SesionCaja>();
    public DbSet<MovimientoCaja> MovimientoCaja => Set<MovimientoCaja>();
    public DbSet<PeriodoContable> PeriodoContable => Set<PeriodoContable>();
    public DbSet<CuentaContable> CuentaContable => Set<CuentaContable>();
    public DbSet<AsientoContable> AsientoContable => Set<AsientoContable>();
    public DbSet<AsientoContableDetalle> AsientoContableDetalle => Set<AsientoContableDetalle>();
    public DbSet<Usuario> Usuario => Set<Usuario>();
    public DbSet<IndicadoresMes> IndicadoresMes => Set<IndicadoresMes>();
    public DbSet<Configuracion> Configuracion => Set<Configuracion>();

    /* Configura conexión SQLite cuando falta. */
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(DatabaseLocation.ConnectionString);
        }
    }

    /* Configura tablas, conversiones y relaciones. */
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IndicadoresMes>(entity =>
        {
            entity.ToTable("IndicadoresMes");
            entity.HasKey(e => e.Mes);
            entity.Property(e => e.Valores).IsRequired();
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.ToTable("Proveedor");
            entity.HasKey(e => e.ProveedorID);
            entity.HasIndex(e => e.ProveedorCodigo).IsUnique();
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Producto");
            entity.HasKey(e => e.ProductoID);
            entity.HasIndex(e => e.ProductoCodigo).IsUnique();
            entity.Property(e => e.PrecioVenta).HasColumnType("REAL");
            entity.Property(e => e.Costo).HasColumnType("REAL");
            entity.HasOne<Proveedor>().WithMany().HasForeignKey(e => e.ProveedorID)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<FacturaCompra>(entity =>
        {
            entity.ToTable("FacturaCompra");
            entity.HasKey(e => e.FacturaCompraID);
            entity.HasIndex(e => e.FacturaCompraCodigo).IsUnique();
            entity.Property(e => e.Subtotal).HasColumnType("REAL");
            entity.Property(e => e.Impuesto).HasColumnType("REAL");
            entity.Property(e => e.Total).HasColumnType("REAL");
            entity.Property(e => e.TipoPago).HasConversion<string>();

            entity.HasOne<Proveedor>()
                .WithMany()
                .HasForeignKey(e => e.ProveedorID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<FacturaCompraDetalle>(entity =>
        {
            entity.ToTable("FacturaCompraDetalle");
            entity.HasKey(e => e.FacturaCompraDetalleID);
            entity.Property(e => e.CostoUnitario).HasColumnType("REAL");
            entity.Property(e => e.Impuesto).HasColumnType("REAL");
            entity.Property(e => e.Subtotal).HasColumnType("REAL");

            entity.HasOne<FacturaCompra>()
                .WithMany()
                .HasForeignKey(e => e.FacturaCompraID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<Producto>()
                .WithMany()
                .HasForeignKey(e => e.ProductoID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Cliente");
            entity.HasKey(e => e.ClienteID);
            entity.HasIndex(e => e.ClienteCodigo).IsUnique();
            entity.Property(e => e.TipoCliente).HasConversion<string>();
        });

        modelBuilder.Entity<FacturaVenta>(entity =>
        {
            entity.ToTable("FacturaVenta");
            entity.HasKey(e => e.FacturaVentaID);
            entity.HasIndex(e => e.FacturaVentaCodigo).IsUnique();
            entity.Property(e => e.Subtotal).HasColumnType("REAL");
            entity.Property(e => e.Impuesto).HasColumnType("REAL");
            entity.Property(e => e.Total).HasColumnType("REAL");
            entity.Property(e => e.TipoPago).HasConversion<string>();

            entity.HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(e => e.ClienteID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Credito>(entity =>
        {
            entity.ToTable("Credito");
            entity.HasKey(e => e.CreditoID);
            entity.HasIndex(e => e.CreditoCodigo).IsUnique();
            entity.Property(e => e.MontoCapital).HasColumnType("REAL");
            entity.Property(e => e.TasaInteres).HasColumnType("REAL");
            entity.Property(e => e.SaldoCapital).HasColumnType("REAL");
            entity.Property(e => e.SaldoInteres).HasColumnType("REAL");
            entity.Property(e => e.Estado).HasConversion<string>();

            entity.HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(e => e.ClienteID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<FacturaVenta>()
                .WithOne()
                .HasForeignKey<Credito>(e => e.FacturaVentaID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<AbonoCredito>(entity =>
        {
            entity.ToTable("AbonoCredito");
            entity.HasKey(e => e.AbonoCreditoID);
            entity.Property(e => e.MontoTotal).HasColumnType("REAL");
            entity.Property(e => e.AbonoInteres).HasColumnType("REAL");
            entity.Property(e => e.AbonoCapital).HasColumnType("REAL");

            entity.HasOne<Credito>()
                .WithMany()
                .HasForeignKey(e => e.CreditoID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<FacturaVentaDetalle>(entity =>
        {
            entity.ToTable("FacturaVentaDetalle");
            entity.HasKey(e => e.FacturaVentaDetalleID);
            entity.Property(e => e.PrecioUnitario).HasColumnType("REAL");
            entity.Property(e => e.CostoUnitario).HasColumnType("REAL");
            entity.Property(e => e.Impuesto).HasColumnType("REAL");
            entity.Property(e => e.Subtotal).HasColumnType("REAL");

            entity.HasOne<FacturaVenta>()
                .WithMany()
                .HasForeignKey(e => e.FacturaVentaID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<Producto>()
                .WithMany()
                .HasForeignKey(e => e.ProductoID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<SesionCaja>(entity =>
        {
            entity.ToTable("SesionCaja");
            entity.HasKey(e => e.SesionCajaID);
            entity.HasIndex(e => e.SesionCajaCodigo).IsUnique();
            entity.Property(e => e.MontoInicial).HasColumnType("REAL");
            entity.Property(e => e.TotalVentasContado).HasColumnType("REAL");
            entity.Property(e => e.TotalOtrosIngresos).HasColumnType("REAL");
            entity.Property(e => e.TotalEgresos).HasColumnType("REAL");
            entity.Property(e => e.MontoEsperado).HasColumnType("REAL");
            entity.Property(e => e.MontoRealContado).HasColumnType("REAL");
            entity.Property(e => e.Diferencia).HasColumnType("REAL");
            entity.Property(e => e.Estado).HasConversion(
                estado => estado == EstadoSesionCaja.CerradaConFaltante ? "Cerrada con Faltante"
                    : estado == EstadoSesionCaja.CerradaConSobrante ? "Cerrada con Sobrante" : estado.HasValue ? estado.Value.ToString() : null,
                texto => texto == "Cerrada con Faltante" ? EstadoSesionCaja.CerradaConFaltante
                    : texto == "Cerrada con Sobrante" ? EstadoSesionCaja.CerradaConSobrante
                    : texto == null ? null : Enum.Parse<EstadoSesionCaja>(texto));
        });

        modelBuilder.Entity<MovimientoCaja>(entity =>
        {
            entity.ToTable("MovimientoCaja");
            entity.HasKey(e => e.MovimientoCajaID);
            entity.Property(e => e.Monto).HasColumnType("REAL");
            entity.Property(e => e.TipoMovimiento).HasConversion<string>();

            entity.HasOne<SesionCaja>()
                .WithMany()
                .HasForeignKey(e => e.SesionCajaID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<FacturaVenta>()
                .WithMany()
                .HasForeignKey(e => e.FacturaVentaID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<AbonoCredito>()
                .WithMany()
                .HasForeignKey(e => e.AbonoCreditoID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<FacturaCompra>()
                .WithMany()
                .HasForeignKey(e => e.FacturaCompraID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<PeriodoContable>(entity =>
        {
            entity.ToTable("PeriodoContable");
            entity.HasKey(e => e.PeriodoContableID);
            entity.HasIndex(e => e.PeriodoContableCodigo).IsUnique();
            entity.Property(e => e.Estado).HasConversion<string>();
        });

        modelBuilder.Entity<CuentaContable>(entity =>
        {
            entity.ToTable("CuentaContable");
            entity.HasKey(e => e.CuentaContableID);
            entity.HasIndex(e => e.CuentaContableCodigo).IsUnique();
            entity.Property(e => e.TipoCuenta).HasConversion<string>();
            entity.Property(e => e.Naturaleza).HasConversion<string>();

            entity.HasOne<CuentaContable>()
                .WithMany()
                .HasForeignKey(e => e.CuentaPadreID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<AsientoContable>(entity =>
        {
            entity.ToTable("AsientoContable");
            entity.HasKey(e => e.AsientoContableID);
            entity.HasIndex(e => e.AsientoContableCodigo).IsUnique();
            entity.HasIndex(e => e.SesionCajaID).IsUnique();
            entity.HasOne<SesionCaja>().WithMany().HasForeignKey(e => e.SesionCajaID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<PeriodoContable>()
                .WithMany()
                .HasForeignKey(e => e.PeriodoContableID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<FacturaVenta>()
                .WithMany()
                .HasForeignKey(e => e.FacturaVentaID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<FacturaCompra>()
                .WithMany()
                .HasForeignKey(e => e.FacturaCompraID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<AbonoCredito>()
                .WithMany()
                .HasForeignKey(e => e.AbonoCreditoID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<MovimientoCaja>()
                .WithMany()
                .HasForeignKey(e => e.MovimientoCajaID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<AsientoContableDetalle>(entity =>
        {
            entity.ToTable("AsientoContableDetalle");
            entity.HasKey(e => e.AsientoContableDetalleID);
            entity.Property(e => e.Debe).HasColumnType("REAL");
            entity.Property(e => e.Haber).HasColumnType("REAL");

            entity.HasOne<AsientoContable>()
                .WithMany()
                .HasForeignKey(e => e.AsientoContableID)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<CuentaContable>()
                .WithMany()
                .HasForeignKey(e => e.CuentaContableID)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(e => e.UsuarioID);
            entity.HasIndex(e => e.UsuarioCodigo).IsUnique();
        });

        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity.ToTable("Configuracion");
            entity.HasKey(e => e.ConfiguracionID);
            entity.Property(e => e.PorcentajeISV).HasColumnType("REAL");
            entity.Property(e => e.TipoPeriodoContable).HasConversion<string>();
        });
    }
}
