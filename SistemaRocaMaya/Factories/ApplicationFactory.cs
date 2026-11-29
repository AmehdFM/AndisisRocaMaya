using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Factories;

/*
Construye servicios compartidos y modelos visuales necesarios para ejecutar operaciones.
Atributos:
- _context: Mantiene contexto compartido de persistencia.
- _authentication: Proporciona autenticación compartida entre pantallas.
- _configuration: Proporciona configuración compartida entre pantallas.
- _users: Gestiona usuarios mediante servicio compartido.
- _customers: Gestiona clientes mediante servicio compartido.
- _suppliers: Gestiona proveedores mediante servicio compartido.
- _products: Gestiona productos mediante servicio compartido.
- _inventory: Gestiona inventario mediante servicio compartido.
- _cash: Gestiona caja mediante servicio compartido.
- _accounting: Gestiona contabilidad mediante servicio compartido.
- _credits: Gestiona créditos mediante servicio compartido.
- _purchases: Gestiona compras mediante servicio compartido.
- _sales: Gestiona ventas mediante servicio compartido.
- _reports: Genera reportes mediante servicio compartido.
Métodos:
- ApplicationFactory: Inicializa contexto y servicios compartidos.
- CreateLoginViewModel: Construye pantalla con servicio autenticador.
- InitializeDatabaseAsync: Aplica migraciones y carga registros.
- CreateShellViewModel: Construye navegación y pantallas operativas.
- Dispose: Libera contexto compartido de persistencia.
*/
public class ApplicationFactory : IDisposable
{
    private readonly AppDbContext _context;
    private readonly AutenticacionService _authentication;
    private readonly ConfiguracionService _configuration;
    private readonly UsuarioService _users;
    private readonly ClienteService _customers;
    private readonly ProveedorService _suppliers;
    private readonly ProductoService _products;
    private readonly InventarioService _inventory;
    private readonly CajaService _cash;
    private readonly ContabilidadService _accounting;
    private readonly CreditoService _credits;
    private readonly CompraService _purchases;
    private readonly VentaService _sales;
    private readonly ReporteService _reports;

    /* Inicializa contexto y servicios compartidos. */
    public ApplicationFactory()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(DatabaseLocation.ConnectionString).Options;
        _context = new AppDbContext(options);
        _authentication = new AutenticacionService(_context);
        _configuration = new ConfiguracionService(_context);
        _users = new UsuarioService(_context);
        _customers = new ClienteService(_context);
        _suppliers = new ProveedorService(_context);
        _products = new ProductoService(_context);
        _inventory = new InventarioService(_context);
        _cash = new CajaService(_context);
        _accounting = new ContabilidadService(_context);
        _credits = new CreditoService(_context, _cash, _accounting);
        _purchases = new CompraService(_context, _inventory, _cash, _accounting);
        _sales = new VentaService(_context, _inventory, _credits, _cash, _accounting);
        _reports = new ReporteService(_context);
    }

    /* Construye pantalla con servicio autenticador. */
    public LoginViewModel CreateLoginViewModel() => new(_authentication);

    /* Aplica migraciones y carga registros. */
    public Task InitializeDatabaseAsync() => DatabaseInitializer.InitializeAsync(_context);

    /* Construye navegación y pantallas operativas. */
    public ShellViewModel CreateShellViewModel() => new(_authentication, _cash,
        new DashboardViewModel(_sales, _cash, _credits, _inventory, _authentication),
        new PosViewModel(_products, _customers, _sales, _cash, _configuration, _authentication),
        new CustomersViewModel(_customers, _authentication),
        new CreditsViewModel(_customers, _credits, _reports, _configuration, _authentication),
        new InventoryViewModel(_products, _inventory, _reports, _configuration, _authentication),
        new PurchasesViewModel(_purchases, _products, _suppliers, _reports, _configuration, _authentication),
        new SuppliersViewModel(_suppliers, _purchases, _authentication),
        new SalesViewModel(_cash, _sales, _reports, _configuration, _authentication),
        new AccountingViewModel(_accounting, _reports, _configuration, _authentication),
        new SettingsViewModel(_configuration, _users, _authentication));

    /* Libera contexto compartido de persistencia. */
    public void Dispose() => _context.Dispose();
}
