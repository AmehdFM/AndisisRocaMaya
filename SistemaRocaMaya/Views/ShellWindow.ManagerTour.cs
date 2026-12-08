using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class ShellWindow
{
    private sealed record ManagerTourStep(string Section, string Text, Func<ShellWindow, FrameworkElement?>? Target = null,
        Action<ShellWindow>? Prepare = null);

    private static readonly ManagerTourStep[] ManagerTourSteps =
    [
        new("Ventas", "Selecciona Ventas en el menú lateral para empezar."),
        new("Ventas", "Cuando haya aperturas, pulsa una tarjeta de Aperturas de caja para consultar las ventas y los abonos de ese día y turno.",
            shell => TourListCard(shell.TourView<SalesView>()?.SessionsList),
            shell => shell.PrepareSalesTourMonth()),
        new("Ventas", "Aquí ves las ventas desglosadas por día y turno. La tabla muestra las líneas de cada venta, el cliente, el producto, la cantidad y el tipo de pago. Puedes cambiar de mes para buscar otra apertura.",
            shell => shell.TourView<SalesView>()?.SalesTable,
            shell =>
            {
                shell.PrepareSalesTourMonth();
                SelectTourListItem(shell.TourView<SalesView>()?.SessionsList);
            }),

        new("Clientes", "Selecciona Clientes en el menú lateral."),
        new("Clientes", "Pulsa la tarjeta de un cliente para abrir su ficha y editar sus datos.",
            shell => TourListCard(shell.TourView<CustomersView>()?.CustomerList)),
        new("Clientes", "La ficha muestra la información del cliente seleccionado. Desde aquí puedes revisar y corregir sus datos.",
            shell => shell.TourView<CustomersView>()?.CustomerEditor,
            shell => SelectTourListItem(shell.TourView<CustomersView>()?.CustomerList)),
        new("Clientes", "Usa Agregar cliente para registrar uno nuevo. Antes de guardar cambios, revisa que los datos sean correctos: la ficha se utiliza en ventas y créditos.",
            shell => shell.TourView<CustomersView>()?.AddCustomerButton),

        new("Crédito", "Selecciona Crédito en el menú lateral."),
        new("Crédito", "A la izquierda está la lista de clientes con crédito. Selecciona una persona para consultar sus movimientos.",
            shell => TourListCard(shell.TourView<CreditsView>()?.ManagerCreditCustomers),
            shell => shell.SelectCreditTourTab(aging: false)),
        new("Crédito", "A la derecha aparece una tarjeta por cada crédito de la persona seleccionada, con sus productos y el estado de pago. Abre Abonos registrados para consultar los pagos.",
            shell => shell.TourView<CreditsView>()?.ManagerCreditMovements,
            shell =>
            {
                shell.SelectCreditTourTab(aging: false);
                SelectTourListItem(shell.TourView<CreditsView>()?.ManagerCreditCustomers);
            }),
        new("Crédito", "Pulsa Antigüedad de saldos para revisar la cartera de crédito.",
            shell => shell.TourView<CreditsView>()?.AgingTab,
            shell => shell.SelectCreditTourTab(aging: false)),
        new("Crédito", "En Antigüedad de saldos, a la izquierda están los clientes con mayor saldo y a la derecha los de mayor atraso. Cada lista muestra hasta cinco clientes. Usa Ver movimientos para abrir su detalle.",
            shell => shell.TourView<CreditsView>()?.AgingPanels,
            shell => shell.SelectCreditTourTab(aging: true)),

        new("Productos", "Selecciona Productos en el menú lateral."),
        new("Productos", "Usa Agregar producto para registrar un nuevo artículo en el catálogo.",
            shell => shell.TourView<InventoryView>()?.AddCatalogProductButton),
        new("Productos", "Pulsa un producto de la lista para abrir su ficha y editar los datos que correspondan.",
            shell => TourListCard(shell.TourView<InventoryView>()?.ProductCatalogList)),
        new("Productos", "En la ficha puedes revisar el nombre, el proveedor, el costo y el precio de venta del producto seleccionado.",
            shell => shell.TourView<InventoryView>()?.ProductEditor,
            shell => SelectTourListItem(shell.TourView<InventoryView>()?.ProductCatalogList)),

        new("Compras", "Selecciona Compras en el menú lateral."),
        new("Compras", "En Registrar compra, selecciona el proveedor para ver sus productos. Luego agrega los artículos con su cantidad y costo.",
            shell => shell.TourView<PurchasesView>()?.SupplierPicker,
            shell => shell.SelectPurchaseTourTab(view => view.RegisterTab)),
        new("Compras", "A la derecha está el carrito. Revisa los productos, las cantidades y los importes antes de registrar la compra.",
            shell => shell.TourView<PurchasesView>()?.CartFeedback,
            shell => shell.SelectPurchaseTourTab(view => view.RegisterTab)),
        new("Compras", "Pulsa Proveedores para consultar el catálogo de proveedores desde esta misma pantalla.",
            shell => shell.TourView<PurchasesView>()?.SuppliersTab,
            shell => shell.SelectPurchaseTourTab(view => view.RegisterTab)),
        new("Compras", "Pulsa la tarjeta de un proveedor para consultar o editar su información.",
            shell => TourListCard(shell.TourView<SuppliersView>()?.SupplierList),
            shell => shell.SelectPurchaseTourTab(view => view.SuppliersTab)),
        new("Compras", "La ficha de la derecha muestra los datos del proveedor seleccionado. Puedes corregirlos y guardar desde esa ficha.",
            shell => shell.TourView<SuppliersView>()?.SupplierEditor,
            shell =>
            {
                shell.SelectPurchaseTourTab(view => view.SuppliersTab);
                SelectTourListItem(shell.TourView<SuppliersView>()?.SupplierList);
            }),
        new("Compras", "Usa Nuevo proveedor para agregar al catálogo un proveedor que todavía no está registrado.",
            shell => shell.TourView<SuppliersView>()?.AddSupplierButton,
            shell => shell.SelectPurchaseTourTab(view => view.SuppliersTab)),
        new("Compras", "Ver historial abre los movimientos de compra del proveedor de esa tarjeta.",
            shell => FindNamedTourControl(TourListCard(shell.TourView<SuppliersView>()?.SupplierList), "SupplierHistoryButton")
                ?? shell.TourView<SuppliersView>()?.SupplierList,
            shell => shell.SelectPurchaseTourTab(view => view.SuppliersTab)),
        new("Compras", "Pulsa Historial de compras para consultar las compras que ya se registraron.",
            shell => shell.TourView<PurchasesView>()?.HistoryTab),
        new("Compras", "En Historial de compras puedes filtrar por proveedor para revisar sus compras, cantidades y cambios de costo.",
            shell => shell.TourView<PurchasesView>()?.HistorySupplierPicker,
            shell => shell.SelectPurchaseTourTab(view => view.HistoryTab)),

        new("Resumen contable", "Selecciona Resumen contable en el menú lateral."),
        new("Resumen contable", "Indica las fechas Desde y Hasta y elige una pestaña para consultar cada razón financiera del período y ver su evolución.",
            shell => shell.TourView<AccountingView>()?.IndicatorTabs),
        new("Libro diario", "Selecciona Libro diario en el menú lateral."),
        new("Libro diario", "Elige un día de la lista para ver los asientos de esa fecha y los movimientos hechos en cada cuenta.",
            shell => shell.TourView<AccountingView>()?.JournalDayList),
        new("Libro mayor", "Selecciona Libro mayor en el menú lateral."),
        new("Libro mayor", "Elige una cuenta para consultar sus movimientos, los importes abonados y acreditados y el saldo al cierre del período.",
            shell => shell.TourView<AccountingView>()?.LedgerAccountList),
        new("Estado de resultados", "Selecciona Estado de resultados en el menú lateral."),
        new("Estado de resultados", "Consulta los ingresos, costos y gastos del mes. El gráfico muestra cómo cambian las utilidades de un mes a otro.",
            shell => shell.TourView<AccountingView>()?.IncomeReportBody),
        new("Estado de situación financiera", "Selecciona Estado de situación financiera en el menú lateral."),
        new("Estado de situación financiera", "Selecciona el período para revisar los saldos de activos, pasivos y patrimonio y comparar cómo cambian de un cierre a otro.",
            shell => shell.TourView<AccountingView>()?.PositionReportBody),
        new(ShellViewModel.KardexSection, "Selecciona Hojas de Kardex en el menú lateral."),
        new(ShellViewModel.KardexSection, "Elige un producto para revisar sus entradas, salidas, cambios de costo y existencias. Las salidas se valoran por PEPS: se consumen primero las unidades que entraron primero.",
            shell => shell.TourView<InventoryView>()?.KardexProductPicker)
    ];

    private async Task ShowManagerTourStepAsync()
    {
        var step = ManagerTourSteps[_tourIndex];
        if (step.Target is null)
        {
            ShowTourNavigation(step.Section, step.Text, "Siguiente");
            return;
        }

        if (!await OpenTourSectionIfNeededAsync(step.Section)) return;
        var tour = _tour;
        step.Prepare?.Invoke(this);
        SectionContent.UpdateLayout();
        if (_viewModel.CurrentViewModel is { IsBusy: true } ||
            (step.Section == "Compras" && _viewModel.Suppliers.IsBusy))
        {
            ShowTourStep("Cargando la información de esta pantalla…", null);
            await WaitForTourDataAsync(_viewModel.CurrentViewModel);
            if (step.Section == "Compras") await WaitForTourDataAsync(_viewModel.Suppliers);
            if (!ReferenceEquals(tour, _tour)) return;
        }

        SectionContent.UpdateLayout();
        ShowTourStep(step.Text, VisibleSpotlight(step.Target(this)),
            _tourIndex + 1 == ManagerTourSteps.Length ? "Finalizar" : "Siguiente");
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

    private void SelectPurchaseTourTab(Func<PurchasesView, TabItem> tab)
    {
        if (TourView<PurchasesView>() is { } view)
            view.PurchaseTabs.SetCurrentValue(Selector.SelectedItemProperty, tab(view));
    }

    private static ListBoxItem? TourListCard(ListBox? list)
    {
        if (list is null || list.Items.Count == 0) return null;
        var item = list.SelectedItem ?? list.Items[0];
        list.ScrollIntoView(item);
        list.UpdateLayout();
        return list.ItemContainerGenerator.ContainerFromItem(item) as ListBoxItem;
    }

    private static void SelectTourListItem(ListBox? list)
    {
        if (list is { SelectedItem: null } && list.Items.Count > 0)
            list.SetCurrentValue(Selector.SelectedItemProperty, list.Items[0]);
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
