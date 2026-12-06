using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Threading;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class ShellWindow
{
    private static readonly IReadOnlyDictionary<string, string> TourDescriptions = new Dictionary<string, string>
    {
        ["Caja"] = "Aquí buscas productos, armas el carrito y cobras la venta. También puedes consultar el estado de la caja y abrirla o cerrarla según tus permisos.",
        ["Ventas"] = "Aquí consultas las ventas registradas. Usa los filtros para encontrar una venta y selecciona una fila para revisar su detalle.",
        ["Clientes"] = "Aquí buscas, registras y editas clientes. La ficha de cada cliente reúne sus datos de contacto e identificación.",
        ["Crédito"] = "Aquí consultas los saldos pendientes y el historial de abonos. Selecciona un crédito para ver su detalle y, si tienes permiso, registrar un pago.",
        ["Productos"] = "Aquí administras el catálogo de productos. Puedes buscar por nombre o código y revisar las existencias, los precios y los datos del proveedor.",
        ["Inventario"] = "Aquí consultas los productos y sus existencias. Usa la búsqueda para localizar lo que necesitas antes de atender una venta.",
        ["Compras"] = "Aquí consultas las compras y registras entradas de productos. Cada compra reúne el proveedor, los artículos, sus cantidades y sus costos.",
        ["Resumen contable"] = "Aquí consultas los indicadores contables y los gráficos del período seleccionado.",
        ["Libro diario"] = "Aquí revisas los asientos en orden cronológico. Selecciona una fecha para consultar los movimientos y sus cargos y abonos.",
        ["Libro mayor"] = "Aquí consultas los movimientos y saldos de una cuenta. Elige la cuenta y el período que quieres revisar.",
        ["Estado de resultados"] = "Aquí revisas los ingresos, costos y gastos del período para conocer la utilidad o pérdida.",
        ["Estado de situación financiera"] = "Aquí consultas los activos, pasivos y patrimonio a la fecha seleccionada.",
        [ShellViewModel.KardexSection] = "Aquí consultas los movimientos por producto. La hoja de Kardex muestra entradas, salidas y existencias para el período elegido."
    };

    private TourAdorner? _tour;
    private AdornerLayer? _tourLayer;
    private Button? _tourStartButton;
    private ListBoxItem? _tourTarget;
    private string[] _tourSections = [];
    private int _tourIndex;

    internal void StartTour(Button startButton)
    {
        if (_tour is not null || _viewModel.IsBusy || _viewModel.CurrentViewModel?.IsBusy == true ||
            _viewModel.Sections.Count == 0 || AdornerLayer.GetAdornerLayer(ShellLayout) is not { } layer) return;

        SessionMenu.IsOpen = false;
        _viewModel.ExitFocus();
        _tourSections = _viewModel.Sections.ToArray();
        _tourIndex = 0;
        _tourStartButton = startButton;
        _tourLayer = layer;
        _tour = new TourAdorner(ShellLayout, () => EndTour(), AdvanceTour);
        layer.Add(_tour);
        ShellLayout.LayoutUpdated += RefreshTourSpotlight;
        PreviewGotKeyboardFocus += KeepTourFocus;
        ContextMenuOpening += BlockTourContextMenu;
        ShowTourDestination();
    }

    private void ShowTourDestination()
    {
        var section = _tourSections[_tourIndex];
        if (section == _viewModel.CurrentSectionTitle)
        {
            ShowTourExplanation();
            return;
        }

        NavigationList.ScrollIntoView(section);
        NavigationList.UpdateLayout();
        if (NavigationList.ItemContainerGenerator.ContainerFromItem(section) is not ListBoxItem item)
        {
            EndTour();
            _viewModel.StatusMessage = "No se pudo mostrar la opción del menú para continuar el recorrido.";
            return;
        }

        _tourTarget = item;
        _tour?.Show(TourTitle, $"Selecciona «{section}» en el menú lateral.", item, allowSpotlightInput: true);
    }

    private void ShowTourLoading(string section)
    {
        _tourTarget = null;
        _tour?.Show(TourTitle, $"Abriendo «{section}»…", null);
    }

    private void ShowTourExplanation()
    {
        _tourTarget = null;
        _tour?.Show(TourTitle, TourDescriptions[_tourSections[_tourIndex]], SectionContent,
            nextLabel: _tourIndex + 1 == _tourSections.Length ? "Finalizar" : "Siguiente");
    }

    private string TourTitle => $"{_tourSections[_tourIndex]} · {_tourIndex + 1} de {_tourSections.Length}";

    private void AdvanceTour()
    {
        if (_tourIndex + 1 == _tourSections.Length)
        {
            EndTour();
            return;
        }

        _tourIndex++;
        ShowTourDestination();
    }

    private void RefreshTourSpotlight(object? sender, EventArgs e) => _tour?.RefreshSpotlight();

    private void BlockTourContextMenu(object sender, ContextMenuEventArgs e) => e.Handled = true;

    private void KeepTourFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (_tour is { } tour && e.NewFocus is DependencyObject focus &&
            !ReferenceEquals(focus, _tourTarget) && !ReferenceEquals(focus, tour.ExitButton) &&
            !ReferenceEquals(focus, tour.ContinueButton))
            e.Handled = true;
    }

    private void HandleTourKey(KeyEventArgs e)
    {
        var tour = _tour!;
        if (e.Key == Key.Escape)
            EndTour();
        else if (e.Key == Key.Tab)
        {
            if (tour.ExitButton.IsKeyboardFocused && _tourTarget is { } target)
                target.Focus();
            else if (tour.ExitButton.IsKeyboardFocused && tour.ContinueButton.IsVisible)
                tour.ContinueButton.Focus();
            else
                tour.ExitButton.Focus();
        }
        else if (e.Key is Key.Enter or Key.Space)
        {
            if (_tourTarget is { IsKeyboardFocused: true } item && item.Content is string section)
                NavigationList.SetCurrentValue(ListBox.SelectedItemProperty, section);
            else if (tour.ExitButton.IsKeyboardFocused || tour.ContinueButton.IsKeyboardFocused)
                return;
        }
        e.Handled = true;
    }

    private void EndTour(bool restoreFocus = true)
    {
        if (_tour is not { } tour) return;
        _tour = null;
        _tourTarget = null;
        ShellLayout.LayoutUpdated -= RefreshTourSpotlight;
        PreviewGotKeyboardFocus -= KeepTourFocus;
        ContextMenuOpening -= BlockTourContextMenu;
        _tourLayer?.Remove(tour);
        _tourLayer = null;
        var startButton = _tourStartButton;
        _tourStartButton = null;
        if (restoreFocus)
            Dispatcher.InvokeAsync(() =>
            {
                if (_tour is null && IsActive)
                    (startButton is { IsVisible: true } ? startButton : SessionButton).Focus();
            }, DispatcherPriority.Input);
    }
}
