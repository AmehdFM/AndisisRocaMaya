using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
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
    private FrameworkElement? _tourSpotlight;
    private string[] _tourSections = [];
    private int _tourIndex;
    private Rect _tourShieldBounds = Rect.Empty;
    private Rect _tourShieldOpening = Rect.Empty;

    private TextBox? TourPracticeEditor => _viewModel.IsEmployee ? _tourSpotlight as TextBox : null;

    internal void StartTour(Button startButton)
    {
        if (_tour is not null || _viewModel.IsBusy || _viewModel.CurrentViewModel?.IsBusy == true ||
            _viewModel.Sections.Count == 0 || AdornerLayer.GetAdornerLayer(ShellLayout) is not { } layer) return;

        SessionMenu.IsOpen = false;
        _viewModel.ExitFocus();
        _tourSections = _viewModel.Sections.ToArray();
        _tourIndex = 0;
        EmployeeCashDemo.Reset();
        _tourStartButton = startButton;
        _tourLayer = layer;
        _tour = new TourAdorner(ShellLayout);
        layer.Add(_tour);
        TourInput.Visibility = Visibility.Visible;
        ShellLayout.LayoutUpdated += RefreshTourSpotlight;
        PreviewGotKeyboardFocus += KeepTourFocus;
        ContextMenuOpening += BlockTourContextMenu;
        if (_viewModel.IsEmployee)
            ShowEmployeeNavigation(EmployeeTourSteps[0]);
        else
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

        ShowTourNavigation(section);
    }

    private void ShowTourNavigation(string section, string? description = null, string? nextLabel = null)
    {
        NavigationList.ScrollIntoView(section);
        NavigationList.UpdateLayout();
        if (NavigationList.ItemContainerGenerator.ContainerFromItem(section) is not ListBoxItem item)
        {
            EndTour();
            _viewModel.StatusMessage = "No se pudo mostrar la opción del menú para continuar el recorrido.";
            return;
        }

        AutomationProperties.SetName(TourDestinationButton, $"Abrir {section}");
        ShowTourStep(description ?? $"Selecciona «{section}» en el menú lateral.", item, nextLabel);
    }

    private async void TourDestination_Click(object sender, RoutedEventArgs e)
    {
        if (!IsTourAction(_tourSpotlight)) return;

        if (_viewModel.IsEmployee)
            await MoveEmployeeTourAsync(1);
        else
            await OpenTourSectionAsync();
    }

    private async void TourPrevious_Click(object sender, RoutedEventArgs e)
    {
        if (_tourSpotlight is null || _tourIndex == 0) return;

        if (_viewModel.IsEmployee)
        {
            await MoveEmployeeTourAsync(-1);
            return;
        }

        _tourIndex--;
        await OpenTourSectionAsync();
    }

    private async Task OpenTourSectionAsync()
    {
        if (_tour is not { } tour) return;

        var section = _tourSections[_tourIndex];
        if (section == _viewModel.CurrentSectionTitle)
        {
            ShowTourExplanation();
            return;
        }

        ShowTourStep($"Abriendo «{section}»…", null);
        await NavigateAndSynchronizeAsync(section);
        if (!ReferenceEquals(tour, _tour)) return;

        if (_viewModel.CurrentSectionTitle == section)
            ShowTourExplanation();
        else
            EndTour();
    }

    private void ShowTourExplanation() =>
        ShowTourStep(TourDescriptions[_tourSections[_tourIndex]], SectionContent,
            _tourIndex + 1 == _tourSections.Length ? "Finalizar" : "Siguiente");

    private void ShowTourStep(string description, FrameworkElement? spotlight, string? nextLabel = null)
    {
        var title = _viewModel.IsEmployee ? _viewModel.CurrentSectionTitle
            : $"{_tourSections[_tourIndex]} · {_tourIndex + 1} de {_tourSections.Length}";
        TourHeading.Text = title;
        TourDescription.Text = description;
        var helpText = $"{title}. {description}";
        AutomationProperties.SetHelpText(TourDestinationButton, helpText);
        AutomationProperties.SetHelpText(TourExitButton, helpText);
        AutomationProperties.SetHelpText(TourPreviousButton, helpText);
        AutomationProperties.SetHelpText(TourContinueButton, helpText);
        _tourSpotlight = spotlight;
        if (_viewModel.IsEmployee && spotlight is Button { Content: string label })
            AutomationProperties.SetName(TourDestinationButton, $"{label} en el recorrido");

        TourPreviousButton.Visibility = _tourIndex > 0 && spotlight is not null
            ? Visibility.Visible : Visibility.Collapsed;
        TourContinueButton.Content = nextLabel;
        TourContinueButton.Visibility = nextLabel is null ? Visibility.Collapsed : Visibility.Visible;
        RefreshTourSpotlight(null, EventArgs.Empty);

        FrameworkElement focus = TourPracticeEditor ?? (FrameworkElement)(IsTourAction(spotlight) ? TourDestinationButton
            : nextLabel is null ? TourExitButton : TourContinueButton);
        var tour = _tour;
        Dispatcher.InvokeAsync(() =>
        {
            if (!ReferenceEquals(tour, _tour) || !focus.IsVisible) return;

            focus.Focus();
            if (focus is TextBox editor) editor.SelectAll();
        }, DispatcherPriority.Loaded);
    }

    private async void TourContinue_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsEmployee && _tourSpotlight is not null)
        {
            if (_tourIndex + 1 == EmployeeTourSteps.Length)
                EndTour();
            else
                await MoveEmployeeTourAsync(1);
            return;
        }

        if (_tourSpotlight != SectionContent) return;
        if (_tourIndex + 1 == _tourSections.Length)
        {
            EndTour();
            return;
        }

        _tourIndex++;
        ShowTourDestination();
    }

    private void TourExit_Click(object sender, RoutedEventArgs e) => EndTour();

    private void RefreshTourSpotlight(object? sender, EventArgs e)
    {
        var opening = Rect.Empty;
        if (_tourSpotlight is { IsVisible: true } spotlight && spotlight.IsDescendantOf(ShellLayout))
        {
            opening = spotlight.TransformToAncestor(ShellLayout)
                .TransformBounds(new Rect(spotlight.RenderSize));
            opening.Intersect(new Rect(ShellLayout.RenderSize));
        }

        UpdateTourShield(new Rect(TourInput.RenderSize), TourPracticeEditor is null ? Rect.Empty : opening);
        var isDestination = IsTourAction(_tourSpotlight);
        _tour?.ShowSpotlight(opening, isDestination || (_viewModel.IsEmployee && !opening.IsEmpty));
        if (_viewModel.IsEmployee)
            PositionEmployeeTourCard(opening);
        if (isDestination && !opening.IsEmpty && opening.Width > 0 && opening.Height > 0)
        {
            // The input grid and adorned shell fill the same window area.
            Canvas.SetLeft(TourDestinationButton, opening.Left);
            Canvas.SetTop(TourDestinationButton, opening.Top);
            TourDestinationButton.Width = opening.Width;
            TourDestinationButton.Height = opening.Height;
            TourDestinationButton.Visibility = Visibility.Visible;
        }
        else
        {
            TourDestinationButton.Visibility = Visibility.Collapsed;
        }
    }

    private void UpdateTourShield(Rect bounds, Rect opening)
    {
        if (bounds == _tourShieldBounds && opening == _tourShieldOpening) return;

        _tourShieldBounds = bounds;
        _tourShieldOpening = opening;
        var surface = new RectangleGeometry(bounds);
        TourShield.Data = opening.IsEmpty ? surface
            : new CombinedGeometry(GeometryCombineMode.Exclude, surface, new RectangleGeometry(opening));
    }

    private bool IsTourAction(FrameworkElement? spotlight) =>
        spotlight is ListBoxItem || (_viewModel.IsEmployee && spotlight is Button);

    private void BlockTourContextMenu(object sender, ContextMenuEventArgs e) => e.Handled = true;

    private void KeepTourFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (e.NewFocus is DependencyObject focus &&
            !ReferenceEquals(focus, TourPracticeEditor) &&
            !ReferenceEquals(focus, TourDestinationButton) &&
            !ReferenceEquals(focus, TourExitButton) &&
            !ReferenceEquals(focus, TourPreviousButton) &&
            !ReferenceEquals(focus, TourContinueButton))
            e.Handled = true;
    }

    private void EndTour(bool restoreFocus = true)
    {
        if (_tour is not { } tour) return;
        _tour = null;
        _tourSpotlight = null;
        ShellLayout.LayoutUpdated -= RefreshTourSpotlight;
        PreviewGotKeyboardFocus -= KeepTourFocus;
        ContextMenuOpening -= BlockTourContextMenu;
        TourInput.Visibility = Visibility.Collapsed;
        EmployeeCashDemo.Visibility = Visibility.Collapsed;
        TourCard.HorizontalAlignment = HorizontalAlignment.Right;
        TourCard.VerticalAlignment = VerticalAlignment.Bottom;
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
