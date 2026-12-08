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
    private TourAdorner? _tour;
    private AdornerLayer? _tourLayer;
    private Button? _tourStartButton;
    private FrameworkElement? _tourSpotlight;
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
            ShowTourNavigation(ManagerTourSteps[0].Section, ManagerTourSteps[0].Text, "Siguiente");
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

        await MoveTourAsync(1);
    }

    private async void TourPrevious_Click(object sender, RoutedEventArgs e)
    {
        if (_tourSpotlight is not null && _tourIndex > 0)
            await MoveTourAsync(-1);
    }

    private async Task MoveTourAsync(int direction)
    {
        if (_viewModel.IsEmployee)
        {
            await MoveEmployeeTourAsync(direction);
            return;
        }

        if (_movingManagerTour) return;
        _movingManagerTour = true;
        _tourIndex += direction;
        try
        {
            await ShowManagerTourStepAsync();
        }
        finally
        {
            _movingManagerTour = false;
        }
    }

    private async Task<bool> OpenTourSectionIfNeededAsync(string section)
    {
        if (_tour is not { } tour) return false;
        if (section == _viewModel.CurrentSectionTitle) return true;

        EmployeeCashDemo.Visibility = Visibility.Collapsed;
        ShowTourStep($"Abriendo {section}…", null);
        await NavigateAndSynchronizeAsync(section);
        if (!ReferenceEquals(tour, _tour)) return false;
        if (_viewModel.CurrentSectionTitle == section) return true;

        EndTour();
        return false;
    }

    private void ShowTourStep(string description, FrameworkElement? spotlight, string? nextLabel = null)
    {
        var title = _viewModel.CurrentSectionTitle;
        TourHeading.Text = title;
        TourDescription.Text = description;
        var helpText = $"{title}. {description}";
        AutomationProperties.SetHelpText(TourDestinationButton, helpText);
        AutomationProperties.SetHelpText(TourExitButton, helpText);
        AutomationProperties.SetHelpText(TourPreviousButton, helpText);
        AutomationProperties.SetHelpText(TourContinueButton, helpText);
        _tourSpotlight = spotlight;
        if (spotlight is TabItem { Header: string tab })
            AutomationProperties.SetName(TourDestinationButton, $"Abrir {tab}");
        else if (spotlight is ListBoxItem item && ItemsControl.ItemsControlFromItemContainer(item) != NavigationList)
            AutomationProperties.SetName(TourDestinationButton, "Seleccionar tarjeta");
        else if (spotlight is Button { Content: string label } && IsTourAction(spotlight))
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
        if (_tourSpotlight is null || _movingManagerTour) return;

        var count = _viewModel.IsEmployee ? EmployeeTourSteps.Length : ManagerTourSteps.Length;
        if (_tourIndex + 1 == count)
            EndTour();
        else
            await MoveTourAsync(1);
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
            for (var parent = VisualTreeHelper.GetParent(spotlight); parent is Visual visual && parent != ShellLayout;
                parent = VisualTreeHelper.GetParent(visual))
            {
                if (parent is ScrollContentPresenter viewport)
                    opening.Intersect(viewport.TransformToAncestor(ShellLayout).TransformBounds(new Rect(viewport.RenderSize)));
            }
        }

        UpdateTourShield(new Rect(TourInput.RenderSize), TourPracticeEditor is null ? Rect.Empty : opening);
        var isDestination = IsTourAction(_tourSpotlight);
        _tour?.ShowSpotlight(opening, !opening.IsEmpty);
        PositionTourCard(opening);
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
        spotlight is ListBoxItem or TabItem || (spotlight is Button &&
            (_viewModel.IsEmployee || ManagerTourSteps[_tourIndex].AdvanceOnClick));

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

    private FrameworkElement VisibleSpotlight(FrameworkElement? element) =>
        element is { IsVisible: true } ? element : SectionContent;

    private static T? FindTourView<T>(DependencyObject parent) where T : FrameworkElement
    {
        if (parent is T view) return view;

        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            if (FindTourView<T>(VisualTreeHelper.GetChild(parent, index)) is { } child) return child;
        }

        return null;
    }

    private void PositionTourCard(Rect opening)
    {
        const double margin = 24;
        var width = TourCard.ActualWidth;
        var height = TourCard.ActualHeight;
        var right = Math.Max(margin, TourInput.ActualWidth - margin - width);
        var bottom = Math.Max(margin, TourInput.ActualHeight - margin - height);

        var horizontal = HorizontalAlignment.Right;
        var vertical = VerticalAlignment.Bottom;
        if (!opening.IsEmpty && width > 0 && height > 0)
        {
            var smallestOverlap = double.PositiveInfinity;
            foreach (var (x, y, h, v) in new[]
            {
                (right, bottom, HorizontalAlignment.Right, VerticalAlignment.Bottom),
                (margin, bottom, HorizontalAlignment.Left, VerticalAlignment.Bottom),
                (right, margin, HorizontalAlignment.Right, VerticalAlignment.Top),
                (margin, margin, HorizontalAlignment.Left, VerticalAlignment.Top)
            })
            {
                var overlap = Rect.Intersect(opening, new Rect(x, y, width, height));
                var area = overlap.IsEmpty ? 0 : overlap.Width * overlap.Height;
                if (area >= smallestOverlap) continue;

                smallestOverlap = area;
                horizontal = h;
                vertical = v;
                if (area == 0) break;
            }
        }

        TourCard.HorizontalAlignment = horizontal;
        TourCard.VerticalAlignment = vertical;
    }

    private void EndTour(bool restoreFocus = true)
    {
        if (_tour is not { } tour) return;
        _tour = null;
        _tourSpotlight = null;
        ClearManagerTourPreview();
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
