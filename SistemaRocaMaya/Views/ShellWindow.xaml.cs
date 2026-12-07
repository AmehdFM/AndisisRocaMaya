using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Coordina navegación sesiones y presentación visual de la ventana principal.
Atributos:
- _factory: Conserva fábrica de servicios compartidos.
- _viewModel: Conserva estado de navegación principal.
- _allowClose: Permite cierre tras finalizar sesión.
- _closeRequested: Evita tramitar más de una solicitud de cierre de ventana.
- _endingSession: Indica finalización de sesión activa.
Métodos:
- ShellWindow: Inicializa servicios y modelo principal.
- ShellWindow_Loaded: Carga datos iniciales del sistema.
- Navigation_SelectionChanged: Navega y sincroniza sección seleccionada.
- SignOut_Click: Cierra sesión y muestra acceso.
- ShellWindow_Closing: Controla salida verificando cierre operativo.
- TryEndSessionAsync: Cierra caja y finaliza sesión.
- ShellWindow_Closed: Libera recursos compartidos del sistema.
- ShellLayout_SizeChanged: Adapta el menú al ancho disponible en DIP.
- Window_PreviewKeyDown: Gestiona atajos del modo enfocado.
*/
public partial class ShellWindow : Window
{
    private readonly ApplicationFactory _factory;
    private readonly ShellViewModel _viewModel;
    private bool _allowClose;
    private bool _closeRequested;
    private bool _endingSession;

    /* Inicializa servicios y modelo principal. */
    public ShellWindow(ApplicationFactory factory)
    {
        InitializeComponent();
        _factory = factory;
        _viewModel = factory.CreateShellViewModel();
        DataContext = _viewModel;
    }

    /* Carga datos iniciales del sistema. */
    private async void ShellWindow_Loaded(object sender, RoutedEventArgs e)
    {
        _viewModel.UpdateSidebarViewport(ShellLayout.ActualWidth);
        await _viewModel.LoadAsync();
    }

    private void ShellLayout_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.WidthChanged && DataContext is ShellViewModel viewModel)
            viewModel.UpdateSidebarViewport(e.NewSize.Width);
    }

    /* Navega y sincroniza sección seleccionada. */
    private async void Navigation_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.OriginalSource != NavigationList || NavigationList.SelectedItem is not string section
            || section == _viewModel.SelectedNavigationSection) return;
        if (_tour is not null)
        {
            NavigationList.SetCurrentValue(ListBox.SelectedItemProperty, _viewModel.SelectedNavigationSection);
            return;
        }

        await NavigateAndSynchronizeAsync(section);
    }

    private async Task NavigateAndSynchronizeAsync(string section)
    {
        await _viewModel.NavigateAsync(section);
        NavigationList.SetCurrentValue(ListBox.SelectedItemProperty, _viewModel.SelectedNavigationSection);
    }

    private void SessionMenu_Click(object sender, RoutedEventArgs e)
    {
        SessionMenu.PlacementTarget = SessionButton;
        SessionMenu.IsOpen = true;
    }

    private void SessionHelp_Click(object sender, RoutedEventArgs e) => StartTour(SessionButton);

    private async void Settings_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.CurrentSectionTitle != ShellViewModel.SettingsSection)
            await _viewModel.NavigateAsync(ShellViewModel.SettingsSection);
    }

    /* Cierra sesión y muestra acceso. */
    private async void SignOut_Click(object sender, RoutedEventArgs e)
    {
        if (_closeRequested || !await TryEndSessionAsync()) return;
        new MainWindow().Show();
        _allowClose = true;
        Close();
    }

    /* Controla salida verificando cierre operativo. */
    private async void ShellWindow_Closing(object? sender, CancelEventArgs e)
    {
        EndTour(restoreFocus: false);
        if (_allowClose) return;
        e.Cancel = true;
        if (_closeRequested || _endingSession) return;
        _closeRequested = true;
        try
        {
            // WPF debe terminar el Closing original aunque el cierre de sesión sea síncrono.
            await Dispatcher.Yield(DispatcherPriority.Normal);
            if (!await TryEndSessionAsync()) return;
            _allowClose = true;
            Close();
        }
        finally
        {
            _closeRequested = false;
        }
    }

    /* Cierra caja y finaliza sesión. */
    private async Task<bool> TryEndSessionAsync()
    {
        if (_endingSession || _viewModel.IsBusy || _viewModel.CurrentViewModel?.IsBusy == true) return false;
        _endingSession = true;
        IsEnabled = false;
        try
        {
            if (_viewModel.IsManager)
            {
                await _viewModel.SignOutAsync();
                return _viewModel.IsSignedOut;
            }
            await _viewModel.Pos.LoadAsync();
            if (!_viewModel.Pos.LastOperationSucceeded)
            {
                _viewModel.StatusMessage = _viewModel.Pos.StatusMessage;
                return false;
            }
            if (_viewModel.Pos.ActiveCashSession is not null)
            {
                var dialog = new CashSessionWindow(isClosing: true, useManualAmount: true) { Owner = this };
                if (dialog.ShowDialog() != true) return false;
                _viewModel.Pos.ClosingAmount = dialog.TotalAmount;
                await _viewModel.Pos.CloseCashAsync();
                if (!_viewModel.Pos.LastOperationSucceeded)
                {
                    _viewModel.StatusMessage = _viewModel.Pos.StatusMessage;
                    return false;
                }
            }
            await _viewModel.SignOutAsync();
            return _viewModel.IsSignedOut;
        }
        finally
        {
            IsEnabled = true;
            _endingSession = false;
        }
    }

    /* Libera recursos compartidos del sistema. */
    private void ShellWindow_Closed(object? sender, EventArgs e) => _factory.Dispose();

    /* Gestiona atajos del modo enfocado. */
    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_tour is not null)
        {
            if (e.Key == Key.Escape)
            {
                EndTour();
                e.Handled = true;
            }
            else if (TourPracticeEditor is { } editor && e.Key == Key.Tab)
            {
                var reverse = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
                if (editor.IsKeyboardFocused)
                {
                    (reverse ? TourPreviousButton : TourContinueButton).Focus();
                    e.Handled = true;
                }
                else if (reverse ? TourContinueButton.IsKeyboardFocused : TourPreviousButton.IsKeyboardFocused)
                {
                    editor.Focus();
                    editor.SelectAll();
                    e.Handled = true;
                }
            }
            else if (!TourInput.IsKeyboardFocusWithin && TourPracticeEditor?.IsKeyboardFocusWithin != true)
            {
                e.Handled = true;
            }
            return;
        }

        if (e.Key == Key.Escape && SessionMenu.IsOpen) return;
        if (e.Key == Key.Escape) _viewModel.ExitFocus();
        else if (e.Key == Key.F11 && _viewModel.CurrentViewModel == _viewModel.Pos) _viewModel.ToggleFocus();
        else return;
        e.Handled = true;
    }
}
