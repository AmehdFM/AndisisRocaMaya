using SistemaRocaMaya.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina ventas, cobros y sesiones de caja desde una pantalla.

Atributos:
- _productoService: Accede al servicio de productos.
- _clienteService: Accede al servicio de clientes.
- _ventaService: Accede al servicio de ventas.
- _cajaService: Accede al servicio de caja.
- _configuracionService: Accede al servicio de configuración.
- _searchText: Recibe criterio textual de búsqueda.
- _selectedCustomer: Conserva el cliente actualmente seleccionado.
- _selectedPaymentMethod: Conserva forma de pago seleccionada.
- _activeCashSession: Conserva sesión de caja abierta.
- _canOpenCashWithoutAuthorization: Indica permiso para abrir directamente.
- _openingAmount: Recibe fondo inicial de caja.
- _cashReceived: Recibe efectivo entregado al cobrar.
- _authorizationCode: Recibe código para autorizar operaciones.
- Products: Agrupa productos disponibles para selección.
- FilteredProducts: Filtra las tarjetas por nombre o código al escribir.
- Customers: Agrupa clientes disponibles para selección.
- CartItems: Agrupa detalles de venta pendientes.
- PaymentMethods: Ofrece formas de pago disponibles.
- IsCashOpen: Indica existencia de caja abierta.
- CashActionLabel: Describe acción disponible para caja.
- TotalAmount: Calcula importe total del conjunto.
- TotalText: Presenta importe total con formato.
- Change: Calcula cambio del efectivo recibido.

Métodos:
- PosViewModel(): Recibe servicios para registrar ventas.
- LoadAsync(): Carga productos, clientes y caja.
- MatchesSearch(): Compara un producto con el texto de búsqueda.
- AddProduct(): Agrega producto al detalle pendiente.
- RemoveCartItem(): Retira detalle del carrito actual.
- ClearCart(): Vacía carrito cuando está disponible.
- CheckoutAsync(): Registra venta verificando cobro autorizado.
- OpenCashAsync(): Abre caja verificando autorización requerida.
- CloseCashAsync(): Cierra caja registrando efectivo contado.
- AuthorizeAsync(): Comprueba autorización para operación solicitada.
- RefreshAsync(): Actualiza catálogos, caja y permisos.
- ResetCart(): Reinicia carrito y datos asociados.
- RefreshTotals(): Notifica cambios en importes calculados.
*/
public partial class PosViewModel : ViewModelBase
{
    private readonly IProductoService _productoService;
    private readonly IClienteService _clienteService;
    private readonly IVentaService _ventaService;
    private readonly ICajaService _cajaService;
    private readonly IConfiguracionService _configuracionService;

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private Cliente? _selectedCustomer;

    [ObservableProperty]
    private TipoPago _selectedPaymentMethod = TipoPago.Contado;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCashOpen))]
    [NotifyPropertyChangedFor(nameof(CashActionLabel))]
    private SesionCaja? _activeCashSession;

    [ObservableProperty]
    private bool _canOpenCashWithoutAuthorization;

    [ObservableProperty]
    private decimal _openingAmount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Change))]
    private decimal _cashReceived;

    [ObservableProperty]
    private string _authorizationCode = "";

    public ObservableCollection<Producto> Products { get; } = [];
    public ICollectionView FilteredProducts { get; }
    public ObservableCollection<Cliente> Customers { get; } = [];
    public ObservableCollection<CartItemViewModel> CartItems { get; } = [];
    public IReadOnlyList<TipoPago> PaymentMethods { get; } = Enum.GetValues<TipoPago>();
    public bool IsCashOpen => ActiveCashSession is not null;
    public string CashActionLabel => IsCashOpen ? "Cerrar caja" : "Abrir caja";
    public decimal TotalAmount => CartItems.Sum(item => item.LineTotal);
    public string TotalText => Money(TotalAmount);
    public decimal Change => Math.Max(0m, CashReceived - TotalAmount);

    /* Recibe servicios para registrar ventas. */
    public PosViewModel(IProductoService productoService, IClienteService clienteService,
        IVentaService ventaService, ICajaService cajaService, IConfiguracionService configuracionService,
        IAutenticacionService authentication) : base(authentication)
    {
        _productoService = productoService;
        _clienteService = clienteService;
        _ventaService = ventaService;
        _cajaService = cajaService;
        _configuracionService = configuracionService;
        FilteredProducts = CollectionViewSource.GetDefaultView(Products);
        FilteredProducts.Filter = MatchesSearch;
    }

    /* Carga productos, clientes y caja. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(RefreshAsync);

    partial void OnSearchTextChanged(string value) => FilteredProducts.Refresh();

    /* Filtra los productos cargados sin consultar la base en cada pulsación. */
    private bool MatchesSearch(object item) => ProductoService.CoincideConBusqueda((Producto)item, SearchText.Trim());

    /* Agrega producto al detalle pendiente. */
    [RelayCommand]
    public void AddProduct(Producto? product)
    {
        if (IsBusy) return;
        if (product is null) return;
        var available = product.Cantidad ?? 0;
        var item = CartItems.FirstOrDefault(row => row.Product.ProductoID == product.ProductoID);
        if (available <= 0 || item?.Quantity >= available)
        {
            StatusMessage = $"Solo hay {available} unidades disponibles de {product.Nombre}.";
            return;
        }
        if (item is not null)
        {
            TryChangeQuantity(item, item.Quantity + 1);
            return;
        }
        if (product.PrecioVenta is not decimal price || price <= 0)
        {
            StatusMessage = $"Registra un precio de venta para {product.Nombre} antes de venderlo.";
            return;
        }
        CartItems.Add(new(product, 1, price));
        StatusMessage = "";
        RefreshTotals();
    }

    public int GetAvailableQuantity(CartItemViewModel item) =>
        Products.FirstOrDefault(product => product.ProductoID == item.Product.ProductoID)?.Cantidad ?? 0;

    /* Conserva cantidades válidas y actualiza los importes del carrito. */
    public bool TryChangeQuantity(CartItemViewModel item, int quantity)
    {
        if (IsBusy || !CartItems.Contains(item)) return false;
        var available = GetAvailableQuantity(item);
        if (quantity <= 0 || quantity > available)
        {
            StatusMessage = $"La cantidad debe estar entre 1 y {available}.";
            return false;
        }
        if (item.Quantity == quantity) return true;
        item.Quantity = quantity;
        StatusMessage = "";
        RefreshTotals();
        return true;
    }

    /* Retira detalle del carrito actual. */
    [RelayCommand]
    public void RemoveCartItem(CartItemViewModel? item)
    {
        if (IsBusy || item is null) return;
        CartItems.Remove(item);
        RefreshTotals();
    }

    /* Vacía carrito cuando está disponible. */
    [RelayCommand]
    public void ClearCart()
    {
        if (IsBusy) return;
        ResetCart();
    }

    /* Registra venta verificando cobro autorizado. */
    [RelayCommand]
    public Task CheckoutAsync() => RunAsync(async () =>
    {
        if (!IsManager && !Authentication.EsModoEmpleado)
            throw new InvalidOperationException("Inicia sesión antes de registrar ventas.");
        if (CartItems.Count == 0) throw new InvalidOperationException("Agrega productos a la venta.");
        if (CartItems.Any(item => item.Quantity <= 0 || item.Quantity > GetAvailableQuantity(item)))
            throw new InvalidOperationException("Revisa las cantidades: no pueden superar las existencias disponibles.");
        Credito? credit = null;
        if (SelectedPaymentMethod == TipoPago.Credito)
        {
            if (SelectedCustomer is null)
                throw new InvalidOperationException("Selecciona un cliente para el crédito.");
            await AuthorizeAsync(false);
            credit = new Credito
            {
                ClienteID = SelectedCustomer.ClienteID,
                TasaInteres = 0m
            };
        }
        else if (CashReceived < TotalAmount)
            throw new InvalidOperationException("El efectivo recibido no cubre el total de la venta.");

        var invoice = new FacturaVenta
        {
            ClienteID = SelectedCustomer?.ClienteID,
            Fecha = DateTime.Now,
            TipoPago = SelectedPaymentMethod
        };
        var lines = CartItems.Select(item => new FacturaVentaDetalle
        {
            ProductoID = item.Product.ProductoID,
            Cantidad = item.Quantity,
            PrecioUnitario = item.UnitPrice
        }).ToArray();
        await _ventaService.RegistrarAsync(invoice, lines, credit);
        ResetCart();
        await RefreshAsync();
        StatusMessage = "Venta realizada con éxito";
    });

    /* Abre caja verificando autorización requerida. */
    [RelayCommand]
    public Task OpenCashAsync() => RunAsync(async () =>
    {
        OpeningLimitAfterRejection = null;
        var configuration = await _configuracionService.ObtenerAsync();
        var employeeAllowed = configuration?.PermitirEmpleadoAbrirCaja == true;
        if (!IsManager && !employeeAllowed && !AutenticacionService.IsValidNumericCode(AuthorizationCode))
        {
            AuthorizationCode = "";
            throw new InvalidOperationException("La operación requiere un código de autorización válido.");
        }
        var code = AuthorizationCode;
        await AuthorizeAsync(employeeAllowed);
        try
        {
            ActiveCashSession = await _cajaService.AbrirAsync(OpeningAmount, limitarAlSaldoContable: !IsManager);
        }
        catch (MontoAperturaExcedidoException error)
        {
            OpeningLimitAfterRejection = error.SaldoDisponible;
            AuthorizationCode = code;
            throw;
        }
        OpeningAmount = 0m;
        StatusMessage = "Caja abierta.";
    });

    internal decimal? OpeningLimitAfterRejection { get; private set; }

    internal async Task<decimal?> PrepareEmployeeCashOpeningAsync()
    {
        decimal? available = null;
        await RunAsync(async () => available = await _cajaService.ObtenerSaldoDisponibleAperturaAsync());
        return available;
    }

    internal async Task<bool> ValidateOpeningCodeAsync(string code) =>
        AutenticacionService.IsValidNumericCode(code) && await Authentication.ValidarCodigoAutorizacionAsync(code);

    internal async Task<CashCloseViewModel?> PrepareCashCloseAsync()
    {
        if (IsBusy || ActiveCashSession is not { } session) return null;

        ResumenCierreCaja? summary = null;
        await RunAsync(async () => summary = await ReadCashCloseSummaryAsync(session.SesionCajaID));
        return summary is null ? null : new CashCloseViewModel(this, summary);
    }

    internal Task<ResumenCierreCaja> ReadCashCloseSummaryAsync(int sessionId) =>
        _cajaService.ObtenerResumenCierreAsync(sessionId);

    internal async Task<IReadOnlyList<MovimientoCaja>?> AuditCashCloseAsync(int sessionId, string code)
    {
        if ((!IsManager && !Authentication.EsModoEmpleado) || !AutenticacionService.IsValidNumericCode(code) ||
            !await Authentication.ValidarCodigoAutorizacionAsync(code))
            return null;

        var current = await _cajaService.ObtenerSesionAbiertaAsync();
        if (current?.SesionCajaID != sessionId)
            throw new InvalidOperationException("La sesión del turno ya no está abierta.");

        return await _cajaService.ObtenerMovimientosAsync(sessionId, soloAbierta: true);
    }

    /* Cierra la sesión mostrada por el diálogo, con o sin diferencia. */
    internal Task CloseCashAsync(ResumenCierreCaja summary, decimal countedAmount) => RunAsync(async () =>
    {
        await AuthorizeAsync(true);
        var closed = await _cajaService.CerrarAsync(summary.SesionCajaID, countedAmount, summary);
        ActiveCashSession = null;
        StatusMessage = $"Caja cerrada. Diferencia: {Money(closed.Diferencia ?? 0m)}";
    });

    /* Comprueba autorización para operación solicitada. */
    private async Task AuthorizeAsync(bool employeeAllowed)
    {
        var code = AuthorizationCode;
        AuthorizationCode = "";
        if (IsManager) return;
        if (!Authentication.EsModoEmpleado)
            throw new InvalidOperationException("Inicia sesión para realizar la operación.");
        if (employeeAllowed) return;
        if (!await Authentication.ValidarCodigoAutorizacionAsync(code))
            throw new InvalidOperationException("La operación requiere un código de autorización válido.");
    }

    /* Actualiza catálogos, caja y permisos. */
    private async Task RefreshAsync()
    {
        ReplaceItems(Products, await _productoService.ObtenerTodosAsync());
        ReplaceItems(Customers, await _clienteService.ObtenerTodosAsync());
        ActiveCashSession = await _cajaService.ObtenerSesionAbiertaAsync();
        var configuration = await _configuracionService.ObtenerAsync();
        CanOpenCashWithoutAuthorization = IsManager
            || Authentication.EsModoEmpleado && configuration?.PermitirEmpleadoAbrirCaja == true;
    }

    /* Reinicia carrito y datos asociados. */
    private void ResetCart()
    {
        CartItems.Clear();
        CashReceived = 0m;
        SelectedCustomer = null;
        AuthorizationCode = "";
        RefreshTotals();
    }

    /* Notifica cambios en importes calculados. */
    private void RefreshTotals()
    {
        OnPropertyChanged(nameof(TotalAmount));
        OnPropertyChanged(nameof(TotalText));
        OnPropertyChanged(nameof(Change));
    }
}
