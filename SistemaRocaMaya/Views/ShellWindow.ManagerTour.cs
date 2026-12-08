using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class ShellWindow
{
    private enum ManagerPreview { None, EditCustomer, NewCustomer, EditProduct, NewProduct, PurchaseCart }

    private sealed record ManagerTourStep(string Section, string Text, Func<ShellWindow, FrameworkElement?>? Target = null,
        Action<ShellWindow>? Prepare = null, Func<ShellWindow, Task>? PrepareAsync = null,
        ManagerPreview Preview = ManagerPreview.None, bool AdvanceOnClick = false);

    private ManagerPreview _managerPreview;
    private FrameworkElement? _managerPreviewForm;
    private Action? _clearManagerPreview;
    private bool _movingManagerTour;

    private static readonly ManagerTourStep[] ManagerTourSteps =
    [
        new("Ventas", "Selecciona Ventas en el menú lateral para empezar."),
        new("Ventas", "Cuando haya aperturas, pulsa una tarjeta de Aperturas de caja para consultar las ventas y los abonos de ese día y turno.",
            shell => TourListCard(shell.TourView<SalesView>()?.SessionsList), shell => shell.PrepareSalesTourMonth()),
        new("Ventas", "Aquí ves las ventas desglosadas por día y turno. La tabla muestra las líneas de cada venta, el cliente, el producto, la cantidad y el tipo de pago. Puedes cambiar de mes para buscar otra apertura.",
            shell => shell.TourView<SalesView>()?.SalesTable, shell =>
            {
                shell.PrepareSalesTourMonth();
                SelectTourListItem(shell.TourView<SalesView>()?.SessionsList);
            }),

        new("Clientes", "Selecciona Clientes en el menú lateral."),
        new("Clientes", "Pulsa la tarjeta de un cliente para abrir su ficha de edición.",
            shell => TourListCard(shell.TourView<CustomersView>()?.CustomerList)),
        CustomerField("La ficha de la derecha muestra los datos del cliente que elegiste.", form => form),
        CustomerField("Marca Empresa / Persona jurídica si el cliente es una empresa. Esto cambia los campos que debes completar.", form => form.CompanyCheckBox),
        CustomerField("Escribe el nombre completo de la persona o la razón social de la empresa.", form => form.NameBox),
        CustomerField("El teléfono sirve para contactar al cliente y dar seguimiento a sus operaciones.", form => form.PhoneBox),
        CustomerField("Identidad identifica a la persona con 13 dígitos. Si es una empresa, ingresa su RTN de 14 dígitos.", form => form.IdentificationBox),
        new("Clientes", "Pulsa Agregar cliente para abrir el formulario de un cliente nuevo.",
            shell => shell.TourView<CustomersView>()?.AddCustomerButton, AdvanceOnClick: true),
        new("Clientes", "La ficha Crear cliente se abre vacía a la derecha. Completa los datos y usa Crear cliente para registrarlo.",
            shell => shell._managerPreviewForm, Preview: ManagerPreview.NewCustomer),
        CustomerField("Modifica los datos de un cliente con sumo cuidado. Comprueba que sea la persona o empresa correcta para evitar inconsistencias con sus ventas, créditos y abonos.", form => form),

        new("Crédito", "Selecciona Crédito en el menú lateral."),
        new("Crédito", "A la izquierda está la lista de clientes con crédito. Selecciona una persona para consultar sus movimientos.",
            shell => TourListCard(shell.TourView<CreditsView>()?.ManagerCreditCustomers), shell => shell.SelectCreditTourTab(aging: false)),
        new("Crédito", "A la derecha aparece una tarjeta por cada crédito del cliente elegido, con su venta, productos y estado de pago.",
            shell => shell.TourView<CreditsView>()?.ManagerCreditMovements, shell =>
            {
                shell.SelectCreditTourTab(aging: false);
                SelectTourListItem(shell.TourView<CreditsView>()?.ManagerCreditCustomers);
            }),
        new("Crédito", "En Abonos registrados quedan los pagos aplicados a este crédito. Cada fila indica su fecha y cuánto se aplicó al capital y al interés. Para registrar un pago nuevo, usa Abonar en la tarjeta.",
            shell => shell.ShowRegisteredPayments()),
        new("Crédito", "Pulsa Antigüedad de saldos para revisar quiénes deben más y quiénes llevan más tiempo en mora.",
            shell => shell.TourView<CreditsView>()?.AgingTab, shell => shell.SelectCreditTourTab(aging: false)),
        new("Crédito", "A la izquierda aparecen hasta cinco clientes con el mayor saldo pendiente, aunque sus pagos estén al día.",
            shell => shell.TourView<CreditsView>()?.AgingBalancePanel, shell => shell.SelectCreditTourTab(aging: true)),
        new("Crédito", "A la derecha aparecen hasta cinco clientes según sus días de mora. En ambas listas puedes abrir los movimientos de cada cliente.",
            shell => shell.TourView<CreditsView>()?.AgingOverduePanel, shell => shell.SelectCreditTourTab(aging: true)),
        new("Crédito", "Pulsa Ver movimientos en una fila para abrir la ficha de ese cliente.",
            shell => shell.AgingTourButton() ?? shell.TourView<CreditsView>()?.AgingTab,
            shell => shell.SelectCreditTourTab(aging: true), AdvanceOnClick: true),
        new("Crédito", "Esta es la ficha de movimientos del cliente. Aquí puedes revisar los créditos que forman su saldo y los abonos aplicados.",
            shell => shell.TourView<CreditsView>()?.ManagerCreditMovements, PrepareAsync: shell => shell.OpenAgingTourCustomerAsync()),

        new("Productos", "Selecciona Productos en el menú lateral."),
        new("Productos", "Pulsa Agregar producto para registrar un artículo en el catálogo.",
            shell => shell.TourView<InventoryView>()?.AddCatalogProductButton, AdvanceOnClick: true),
        ProductField("Escribe el nombre con el que identificarás el producto en ventas, compras e inventario.", form => form.NameInput),
        ProductField("El costo de compra es lo que pagas por una unidad.", form => form.CostInput),
        ProductField("El precio de venta es lo que se cobrará al cliente por unidad.", form => form.PriceInput),
        ProductField("Asigna el proveedor que suministra este producto o elige Sin proveedor. Si asignas un proveedor al crear el producto, el costo y el precio se ingresan al registrar la compra.", form => form.SupplierPicker),
        new("Productos", "Pulsa una tarjeta del catálogo para abrir la ficha de un producto existente.",
            shell => TourListCard(shell.TourView<InventoryView>()?.ProductCatalogList)),
        ProductField("El código identifica al producto y la existencia muestra sus unidades disponibles. Edita con cuidado: cambiar el nombre, proveedor, costo o precio puede dificultar la conciliación con compras, ventas e inventario.",
            form => form.CodeFields, ManagerPreview.EditProduct),

        new("Compras", "Selecciona Compras en el menú lateral."),
        PurchaseStep("A la derecha está el carrito. Aquí revisas el tipo de pago, los artículos y el total antes de registrar una compra.", view => view.PurchaseCartPanel),
        PurchaseStep("Selecciona el proveedor de la compra. Si todavía no existe, créalo en la pestaña Proveedores.", view => view.SupplierPicker),
        PurchaseStep("Elige un producto del proveedor seleccionado. Si falta en la lista, usa Crear producto y regístralo con ese proveedor.", view => view.PurchaseProductPicker),
        PurchaseStep("Indica cuántas unidades recibiste.", view => view.QuantityInput),
        PurchaseStep("Ingresa el costo por unidad que aparece en la compra.", view => view.UnitCostInput),
        PurchaseStep("Si corresponde, ingresa el precio al que venderás cada unidad.", view => view.SalePriceInput),
        PurchaseStep("Pulsa Agregar al carrito para revisar la línea antes de registrar la compra.", view => view.AddToCartButton, click: true),
        PurchaseStep("Este artículo es de ejemplo. La línea muestra la cantidad, los precios y el total. Puedes quitar una línea incorrecta con el botón de su fila.",
            view => view.PurchaseCartGrid, preview: ManagerPreview.PurchaseCart),
        PurchaseStep("Comprar confirma el carrito y registra la compra. Verifica el proveedor, las cantidades y los importes antes de pulsarlo.",
            view => view.BuyButton, preview: ManagerPreview.PurchaseCart),
        new("Compras", "Pulsa Proveedores para abrir el catálogo desde Compras.",
            shell => shell.TourView<PurchasesView>()?.SuppliersTab, shell => shell.SelectPurchaseTourTab(view => view.RegisterTab)),
        new("Compras", "Aquí está la lista de proveedores. Pulsa una tarjeta para consultar sus datos.",
            shell => TourListCard(shell.TourView<SuppliersView>()?.SupplierList), shell => shell.SelectPurchaseTourTab(view => view.SuppliersTab)),
        SupplierField("La ficha de la derecha muestra los datos del proveedor seleccionado."),
        SupplierField("Nombre del proveedor identifica a la persona o empresa que suministra la mercadería.", "SupplierName"),
        SupplierField("El RTN es el registro tributario que identifica al proveedor en sus documentos fiscales.", "SupplierRtn"),
        SupplierField("El teléfono sirve para contactar al proveedor y coordinar pedidos o entregas.", "SupplierPhone"),
        SupplierField("El correo permite contactar al proveedor y solicitar documentos como sus facturas.", "SupplierEmail"),
        SupplierField("Verifica cada cambio antes de guardar. Editar los datos sin comprobarlos puede generar inconsistencias con las compras y sus documentos."),
        new("Compras", "Usa Nuevo proveedor cuando todavía no esté registrado en el catálogo.",
            shell => shell.TourView<SuppliersView>()?.AddSupplierButton, shell => shell.SelectPurchaseTourTab(view => view.SuppliersTab)),
        new("Compras", "Pulsa Ver historial para consultar las compras del proveedor de esa tarjeta.",
            shell => FindNamedTourControl(TourListCard(shell.TourView<SuppliersView>()?.SupplierList), "SupplierHistoryButton")
                ?? shell.TourView<SuppliersView>()?.SupplierList,
            shell => shell.SelectPurchaseTourTab(view => view.SuppliersTab), AdvanceOnClick: true),
        new("Compras", "Historial de compras reúne las compras registradas. También puedes abrirlo desde esta pestaña.",
            shell => shell.TourView<PurchasesView>()?.HistoryTab, PrepareAsync: shell => shell.OpenTourSupplierHistoryAsync()),
        HistoryStep("Proveedor limita el historial a las compras de un proveedor. Puedes elegir Todos para recuperar la vista general.", view => view.HistorySupplierPicker),
        HistoryStep("Producto limita el historial a un artículo para comparar sus compras y cambios de costo.", view => view.HistoryProductPicker),
        HistoryStep("Desde indica el primer día que quieres incluir en la consulta.", view => view.HistoryStartPicker),
        HistoryStep("Hasta indica el último día del rango. Puedes combinar las fechas con los filtros de proveedor y producto.", view => view.HistoryEndPicker),

        new("Resumen contable", "Selecciona Resumen contable en el menú lateral."),
        AccountingStep("Resumen contable", "Elige la fecha Desde para iniciar el período de los seis indicadores.", view => view.IndicatorStartPicker),
        AccountingStep("Resumen contable", "Elige la fecha Hasta para cerrar el período. Cada pestaña muestra el valor y la evolución del indicador.", view => view.IndicatorEndPicker),
        RatioStep("Margen bruto", "Indica qué porcentaje de las ventas queda después de descontar el costo de la mercadería vendida."),
        RatioStep("Margen neto", "Muestra qué porcentaje de los ingresos queda como utilidad después de costos y gastos."),
        RatioStep("Liquidez corriente", "Mide cuántos lempiras de activos corrientes hay por cada lempira de deuda a corto plazo."),
        RatioStep("Prueba ácida", "Mide la capacidad de cubrir las deudas de corto plazo con los activos corrientes, excluyendo el inventario."),
        RatioStep("Endeudamiento total", "Indica qué porcentaje de los activos está financiado con deudas."),
        RatioStep("Rentabilidad del patrimonio", "Muestra la utilidad del período como porcentaje del patrimonio del negocio."),

        new("Libro diario", "Selecciona Libro diario en el menú lateral."),
        .. PeriodSteps("Libro diario", "consultar los asientos"),
        AccountingStep("Libro diario", "La lista muestra los días de ese mes que tienen asientos. Elige un día para ver sus registros.",
            view => view.JournalDayList),
        AccountingStep("Libro diario", "Cada asiento reúne las líneas de una operación. Lee la hora, la factura si existe, la cuenta y el concepto. Abonado corresponde al debe y Acreditado al haber. Ambos totales deben coincidir por asiento.",
            view => view.JournalTable, view => SelectTourListItem(view.JournalDayList)),

        new("Libro mayor", "Selecciona Libro mayor en el menú lateral."),
        .. PeriodSteps("Libro mayor", "revisar la actividad por cuenta"),
        AccountingStep("Libro mayor", "El libro mayor agrupa los asientos por cuenta. Selecciona una en esta lista para ver solo los movimientos que le corresponden.",
            view => view.LedgerAccountList),
        AccountingStep("Libro mayor", "Aquí están los movimientos de la cuenta elegida con su fecha, asiento, concepto, debe y haber. Al pie puedes ver los totales y el saldo al cierre.",
            view => view.LedgerMovementsPanel, view => SelectTourListItem(view.LedgerAccountList)),

        new("Estado de resultados", "Selecciona Estado de resultados en el menú lateral."),
        .. PeriodSteps("Estado de resultados", "consultar ingresos, costos y gastos"),
        AccountingStep("Estado de resultados", "Las filas muestran las cuentas y sus saldos. Los ingresos menos el costo de venta dan la utilidad bruta. Al descontar los gastos y aplicar los demás resultados obtienes la utilidad o pérdida neta.",
            view => view.IncomeLinesTable),
        AccountingStep("Estado de resultados", "La gráfica compara ingresos, gastos y utilidad neta por mes. Úsala para ver cómo ha cambiado el resultado.",
            view => view.IncomePlot),

        new("Estado de situación financiera", "Selecciona Estado de situación financiera en el menú lateral."),
        .. PeriodSteps("Estado de situación financiera", "ver los saldos al cierre del período"),
        AccountingStep("Estado de situación financiera", "La división izquierda muestra los activos, es decir, lo que el negocio tiene o le deben, como efectivo, inventario y cuentas por cobrar.",
            view => view.PositionAssetsPanel),
        AccountingStep("Estado de situación financiera", "La división derecha muestra los pasivos, que son las deudas del negocio, y el patrimonio, que incluye el capital y los resultados acumulados.",
            view => view.PositionLiabilitiesPanel),
        AccountingStep("Estado de situación financiera", "Aquí se comprueba que los activos sean iguales a la suma de pasivos y patrimonio. El resultado acumulado del negocio forma parte del patrimonio.",
            view => view.PositionTotals),
        AccountingStep("Estado de situación financiera", "La gráfica compara los saldos de activos, pasivos y patrimonio en la fecha de corte elegida.",
            view => view.PositionPlot),

        new(ShellViewModel.KardexSection, "Selecciona Hojas de Kardex en el menú lateral."),
        new(ShellViewModel.KardexSection, "Busca un producto por nombre o escribe su número de producto y pulsa Enter. El filtro muestra solo los movimientos del artículo elegido.",
            shell => shell.TourView<InventoryView>()?.KardexProductPicker),
        new(ShellViewModel.KardexSection, "El Kardex muestra las entradas, salidas y existencias del producto, con sus cantidades y costos. Las salidas se valoran por PEPS: primero se usan las unidades más antiguas.",
            shell => shell.TourView<InventoryView>()?.KardexTable,
            shell => SelectTourListItem(shell.TourView<InventoryView>()?.KardexProductPicker))
    ];

    private static ManagerTourStep CustomerField(string text, Func<CustomerEditForm, FrameworkElement> target) =>
        new("Clientes", text, shell => shell._managerPreviewForm is CustomerEditForm form ? target(form) : null,
            Preview: ManagerPreview.EditCustomer);

    private static ManagerTourStep ProductField(string text, Func<ProductEditForm, FrameworkElement> target,
        ManagerPreview preview = ManagerPreview.NewProduct) =>
        new("Productos", text, shell => shell._managerPreviewForm is ProductEditForm form ? target(form) : null, Preview: preview);

    private static ManagerTourStep PurchaseStep(string text, Func<PurchasesView, FrameworkElement> target, bool click = false,
        ManagerPreview preview = ManagerPreview.None) =>
        new("Compras", text, shell => shell.TourView<PurchasesView>() is { } view ? target(view) : null,
            shell => shell.SelectPurchaseTourTab(view => view.RegisterTab), Preview: preview, AdvanceOnClick: click);

    private static ManagerTourStep HistoryStep(string text, Func<PurchasesView, FrameworkElement> target) =>
        new("Compras", text, shell => shell.TourView<PurchasesView>() is { } view ? target(view) : null,
            shell => shell.SelectPurchaseTourTab(view => view.HistoryTab));

    private static ManagerTourStep SupplierField(string text, string? field = null) =>
        new("Compras", text, shell =>
        {
            var editor = shell.TourView<SuppliersView>()?.SupplierEditor;
            return field is null ? editor : FindNamedTourControl(editor, field) ?? editor;
        }, shell =>
        {
            shell.SelectPurchaseTourTab(view => view.SuppliersTab);
            SelectTourListItem(shell.TourView<SuppliersView>()?.SupplierList);
        });

    private static ManagerTourStep AccountingStep(string section, string text, Func<AccountingView, FrameworkElement> target,
        Action<AccountingView>? prepare = null) =>
        new(section, text, shell => shell.TourView<AccountingView>() is { } view ? target(view) : null,
            shell => { if (shell.TourView<AccountingView>() is { } view) prepare?.Invoke(view); });

    private static ManagerTourStep[] PeriodSteps(string section, string purpose) =>
    [
        AccountingStep(section, $"Selecciona el mes para {purpose}.", view => view.AccountingMonthPicker),
        AccountingStep(section, "Selecciona el año para completar el filtro del período.", view => view.AccountingYearPicker)
    ];

    private static ManagerTourStep RatioStep(string name, string text) =>
        new("Resumen contable", $"{name}. {text}", shell => shell.TourView<AccountingView>()?.IndicatorTabs, shell =>
        {
            var tabs = shell.TourView<AccountingView>()?.IndicatorTabs;
            if (tabs?.Items.OfType<AccountingIndicatorViewModel>().FirstOrDefault(indicator => indicator.Nombre == name) is { } indicator)
                tabs.SetCurrentValue(Selector.SelectedItemProperty, indicator);
        });

    private async Task ShowManagerTourStepAsync()
    {
        var step = ManagerTourSteps[_tourIndex];
        if (_managerPreview != step.Preview) ClearManagerTourPreview();
        if (step.Target is null)
        {
            ShowTourNavigation(step.Section, step.Text, "Siguiente");
            return;
        }

        if (!await OpenTourSectionIfNeededAsync(step.Section)) return;
        var tour = _tour;
        step.Prepare?.Invoke(this);
        if (step.PrepareAsync is not null)
        {
            ShowTourStep("Cargando la información de esta pantalla…", null);
            await step.PrepareAsync(this);
            if (!ReferenceEquals(tour, _tour)) return;
        }

        if (_viewModel.CurrentViewModel is { IsBusy: true } || (step.Section == "Compras" && _viewModel.Suppliers.IsBusy))
        {
            ShowTourStep("Cargando la información de esta pantalla…", null);
            await WaitForTourDataAsync(_viewModel.CurrentViewModel);
            if (step.Section == "Compras") await WaitForTourDataAsync(_viewModel.Suppliers);
            if (!ReferenceEquals(tour, _tour)) return;
        }

        PrepareManagerPreview(step.Preview);
        SectionContent.UpdateLayout();
        var target = VisibleSpotlight(step.Target(this));
        target.BringIntoView();
        await Dispatcher.Yield(DispatcherPriority.Loaded);
        if (!ReferenceEquals(tour, _tour)) return;

        SectionContent.UpdateLayout();
        ShowTourStep(step.Text, target, _tourIndex + 1 == ManagerTourSteps.Length ? "Finalizar" : "Siguiente");
    }

    private void PrepareManagerPreview(ManagerPreview preview)
    {
        if (preview == _managerPreview) return;
        _managerPreview = preview;
        switch (preview)
        {
            case ManagerPreview.EditCustomer or ManagerPreview.NewCustomer when TourView<CustomersView>() is { } customers:
            {
                var form = new CustomerEditForm();
                form.Prepare(_viewModel.Customers.CreateTourPreview(preview == ManagerPreview.NewCustomer));
                MountManagerPreview(customers.CustomerEditor, form);
                break;
            }
            case ManagerPreview.EditProduct or ManagerPreview.NewProduct when TourView<InventoryView>() is { } inventory:
            {
                var form = new ProductEditForm();
                form.Prepare(_viewModel.Inventory.CreateTourPreview(preview == ManagerPreview.NewProduct));
                MountManagerPreview(inventory.ProductEditor, form);
                break;
            }
            case ManagerPreview.PurchaseCart when TourView<PurchasesView>() is { } purchases:
                _clearManagerPreview = purchases.ShowTourCart();
                break;
        }
    }

    private void MountManagerPreview(FrameworkElement original, FrameworkElement form)
    {
        if (original.Parent is not Grid grid) return;
        var originalVisibility = original.Visibility;
        form.IsHitTestVisible = false;
        Grid.SetColumn(form, Grid.GetColumn(original));
        original.SetCurrentValue(VisibilityProperty, Visibility.Collapsed);
        grid.Children.Add(form);
        _managerPreviewForm = form;
        _clearManagerPreview = () =>
        {
            grid.Children.Remove(form);
            original.SetCurrentValue(VisibilityProperty, originalVisibility);
        };
    }

    private void ClearManagerTourPreview()
    {
        _clearManagerPreview?.Invoke();
        _clearManagerPreview = null;
        _managerPreviewForm = null;
        _managerPreview = ManagerPreview.None;
    }

    private T? TourView<T>() where T : FrameworkElement => FindTourView<T>(SectionContent);

    private void PrepareSalesTourMonth()
    {
        var sales = _viewModel.Sales;
        if (sales.CashSessions.Count == 0 &&
            sales.Months.FirstOrDefault(month => month != sales.SelectedMonth) is { Year: > 1 } month)
            sales.SelectedMonth = month;
    }

    private void SelectCreditTourTab(bool aging)
    {
        if (TourView<CreditsView>() is { } view)
            view.CreditTabs.SetCurrentValue(Selector.SelectedItemProperty, aging ? view.AgingTab : view.MovementsTab);
    }

    private FrameworkElement? ShowRegisteredPayments()
    {
        if (TourView<CreditsView>() is not { } view) return null;
        var invoices = view.ManagerCreditInvoices;
        var paid = _viewModel.Credits.CustomerInvoices.FirstOrDefault(invoice => invoice.Abonos.Count > 0);
        var card = paid is null ? null : invoices.ItemContainerGenerator.ContainerFromItem(paid);
        var target = FindNamedTourControl(card, "RegisteredPayments") ?? FindNamedTourControl(invoices, "RegisteredPayments");
        if (target is not Expander payments) return view.ManagerCreditMovements;
        payments.SetCurrentValue(Expander.IsExpandedProperty, true);
        return payments;
    }

    private FrameworkElement? AgingTourButton()
    {
        if (TourView<CreditsView>() is not { } view) return null;
        return FindNamedTourControl(view.AgingOverdueCustomers, "AgingMovementsButton")
            ?? FindNamedTourControl(view.AgingBalanceCustomers, "AgingMovementsButton");
    }

    private async Task OpenAgingTourCustomerAsync()
    {
        if (TourView<CreditsView>() is not { } view) return;
        var model = _viewModel.Credits;
        var row = model.OverdueBars.FirstOrDefault() ?? model.BalanceBars.FirstOrDefault();
        if (row is not null)
            await view.OpenAgingCustomerAsync(model, row);
        else
        {
            SelectCreditTourTab(aging: false);
            SelectTourListItem(view.ManagerCreditCustomers);
        }
    }

    private void SelectPurchaseTourTab(Func<PurchasesView, TabItem> tab)
    {
        if (TourView<PurchasesView>() is not { } view) return;
        view.PurchaseTabs.SetCurrentValue(Selector.SelectedItemProperty, tab(view));
        SectionContent.UpdateLayout();
    }

    private async Task OpenTourSupplierHistoryAsync()
    {
        if (_viewModel.Suppliers.SelectedSupplier is { } supplier)
            await _viewModel.Purchases.OpenSupplierHistoryAsync(supplier.ProveedorID);
        SelectPurchaseTourTab(view => view.HistoryTab);
    }

    private static ListBoxItem? TourListCard(ListBox? list)
    {
        if (list is null || list.Items.Count == 0) return null;
        var item = list.SelectedItem ?? list.Items[0];
        list.ScrollIntoView(item);
        list.UpdateLayout();
        return list.ItemContainerGenerator.ContainerFromItem(item) as ListBoxItem;
    }

    private static void SelectTourListItem(Selector? selector)
    {
        if (selector is { SelectedItem: null } && selector.Items.Count > 0)
            selector.SetCurrentValue(Selector.SelectedItemProperty, selector.Items[0]);
    }

    private static FrameworkElement? FindNamedTourControl(DependencyObject? parent, string name)
    {
        if (parent is null) return null;
        if (parent is FrameworkElement element && element.Name == name) return element;

        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            if (FindNamedTourControl(VisualTreeHelper.GetChild(parent, index), name) is { } child) return child;
        }

        return null;
    }

    private static async Task WaitForTourDataAsync(ViewModelBase? model)
    {
        if (model is not { IsBusy: true }) return;
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModelBase.IsBusy) && !model.IsBusy) ready.TrySetResult();
        }

        model.PropertyChanged += OnChanged;
        try
        {
            await ready.Task;
        }
        finally
        {
            model.PropertyChanged -= OnChanged;
        }
    }
}
