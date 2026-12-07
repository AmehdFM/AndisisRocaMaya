using System.Windows;
using System.Windows.Media;

namespace SistemaRocaMaya.Views;

public partial class ShellWindow
{
    private sealed record EmployeeTourStep(string Section, string Text, string? Target = null, EmployeeCashPracticeStep? Practice = null);

    private static readonly EmployeeTourStep[] EmployeeTourSteps =
    [
        new("Caja", "Selecciona Caja en el menú lateral para empezar."),
        new("Caja", "Pulsa Abrir caja al comenzar tu turno. Si el sistema pide autorización, solicítala a gerencia. Usa Cerrar caja al final del turno.",
            Practice: EmployeeCashPracticeStep.Open),
        new("Caja", "En la ventana de apertura escribe cuántos billetes y monedas tienes de cada denominación. Por ejemplo, 2 billetes de L 100.00 suman L 200.00. Revisa el total antes de confirmar.",
            Practice: EmployeeCashPracticeStep.Count),
        new("Caja", "Busca por nombre o código y pulsa Agregar en el producto para llevarlo al carrito. Para practicar usaremos una copia del producto Gasa estéril 10 × 10 cm (paquete).",
            Practice: EmployeeCashPracticeStep.Add),
        new("Caja", "En Venta actual, a la derecha, prueba cambiar Cantidad a 2. El total del ejemplo será L 100.00. Las existencias se actualizan al registrar la venta. Usa × para quitar un producto o Vaciar para limpiar el carrito.",
            Practice: EmployeeCashPracticeStep.Quantity),
        new("Caja", "Elige Contado si el cliente paga ahora o Crédito si queda un saldo pendiente. Para crédito selecciona un cliente o usa Crear cliente. El crédito puede tener restricciones y requerir autorización. Consúltalo con gerencia.",
            Practice: EmployeeCashPracticeStep.Payment),
        new("Caja", "Después de agregar los productos y revisar el total, pulsa Cobrar. Si es al contado, ingresa el efectivo recibido y revisa el cambio. Si es a crédito, el botón dice Registrar venta a crédito.",
            Practice: EmployeeCashPracticeStep.Checkout),
        new("Crédito", "Selecciona Crédito en el menú lateral."),
        new("Crédito", "Busca al cliente por nombre, número o identidad. Al seleccionarlo puedes consultar sus créditos del día en la sesión de caja actual y ver la hora, los productos y el saldo pendiente.",
            nameof(CreditsView.EmployeeCreditCustomers)),
        new("Crédito", "Usa Cobrar en la fila del crédito e indica el importe que recibiste. Para registrar el pago necesitas el permiso correspondiente o la autorización de gerencia.",
            nameof(CreditsView.EmployeeCreditSales)),
        new("Inventario", "Selecciona Inventario en el menú lateral."),
        new("Inventario", "Busca por nombre o código para consultar los productos. La cifra de Unidades indica las existencias de cada uno.",
            nameof(InventoryView.EmployeeInventoryList))
    ];

    private void EmployeeHelp_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsEmployee)
            StartTour(SessionButton);
    }

    private void ShowEmployeeNavigation(EmployeeTourStep step)
    {
        EmployeeCashDemo.Visibility = Visibility.Collapsed;
        ShowTourNavigation(step.Section, step.Text, "Siguiente");
    }

    private async Task MoveEmployeeTourAsync(int direction)
    {
        if (_tour is not { } tour) return;

        _tourIndex += direction;
        var step = EmployeeTourSteps[_tourIndex];

        if (step.Target is null && step.Practice is null)
        {
            ShowEmployeeNavigation(step);
            return;
        }

        if (_viewModel.CurrentSectionTitle != step.Section)
        {
            EmployeeCashDemo.Visibility = Visibility.Collapsed;
            ShowTourStep($"Abriendo «{step.Section}»…", null);
            await NavigateAndSynchronizeAsync(step.Section);
            if (!ReferenceEquals(tour, _tour)) return;
            if (_viewModel.CurrentSectionTitle != step.Section)
            {
                EndTour();
                return;
            }
        }

        SectionContent.UpdateLayout();
        var spotlight = EmployeeSpotlight(step);
        ShellLayout.UpdateLayout();
        ShowTourStep(step.Text, spotlight,
            _tourIndex + 1 == EmployeeTourSteps.Length ? "Finalizar" : "Siguiente");
    }

    private FrameworkElement EmployeeSpotlight(EmployeeTourStep step)
    {
        EmployeeCashDemo.Visibility = Visibility.Collapsed;

        if (step.Practice is { } practice)
            return EmployeeCashDemo.ShowStep(practice);

        if (step.Section == "Crédito")
        {
            if (FindTourView<CreditsView>(SectionContent) is not { } credits) return SectionContent;

            return step.Target == nameof(CreditsView.EmployeeCreditCustomers)
                ? VisibleSpotlight(credits.EmployeeCreditCustomers)
                : VisibleSpotlight(credits.EmployeeCreditSales);
        }

        return VisibleSpotlight(FindTourView<InventoryView>(SectionContent)?.EmployeeInventoryList);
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

    private void PositionEmployeeTourCard(Rect opening)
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
}
