using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Win32;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;

namespace SistemaRocaMaya.ViewModels;

/*
Comparte autenticación, estados operativos y utilidades para los modelos visuales.

Atributos:
- Authentication: Proporciona autenticación y sesión actual.
- _statusMessage: Presenta resultado de operación actual.
- _isBusy: Indica operación actualmente en curso.
- LastOperationSucceeded: Indica éxito de última operación.
- IsManager: Determina acceso autenticado de gerencia.

Métodos:
- ViewModelBase(): Conserva autenticación compartida entre pantallas.
- LoadAsync(): Ofrece carga predeterminada sin operaciones.
- RunAsync(): Ejecuta operación controlando estado operativo.
- RequireManager(): Exige acceso autenticado de gerencia.
- ReplaceItems(): Reemplaza contenido de colección observable.
- Money(): Formatea importe monetario en lempiras.
- GetReportIssuerAsync(): Obtiene datos empresariales y el usuario emisor.
- ExportReport(): Guarda documento mediante diálogo local.
- PrintReport(): Imprime documento mediante diálogo local.
*/
public abstract partial class ViewModelBase : ObservableObject
{
    protected readonly IAutenticacionService Authentication;

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private bool _isBusy;

    public bool LastOperationSucceeded { get; private set; }

    public bool IsManager => Authentication.UsuarioActual?.Activo == true && !Authentication.EsModoEmpleado;

    /* Conserva autenticación compartida entre pantallas. */
    protected ViewModelBase(IAutenticacionService authentication)
    {
        Authentication = authentication;
    }

    /* Ofrece carga predeterminada sin operaciones. */
    public virtual Task LoadAsync() => Task.CompletedTask;

    /* Ejecuta operación controlando estado operativo. */
    protected async Task RunAsync(Func<Task> action)
    {
        if (IsBusy) return;
        LastOperationSucceeded = false;
        IsBusy = true;
        StatusMessage = "";
        OnPropertyChanged(nameof(IsManager));
        try
        {
            await action();
            LastOperationSucceeded = true;
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private CancellationTokenSource? _pendingFilterRefresh;

    protected async void ScheduleFilterRefresh(Func<Task> refresh)
    {
        CancelPendingFilterRefresh();
        using var pending = new CancellationTokenSource();
        _pendingFilterRefresh = pending;
        try
        {
            await Task.Delay(500, pending.Token);
            while (IsBusy)
                await Task.Delay(50, pending.Token);
            pending.Token.ThrowIfCancellationRequested();
            _pendingFilterRefresh = null;
            if (IsManager || Authentication.EsModoEmpleado)
                await refresh();
        }
        catch (OperationCanceledException) when (pending.IsCancellationRequested)
        {
        }
    }

    internal void CancelPendingFilterRefresh()
    {
        _pendingFilterRefresh?.Cancel();
        _pendingFilterRefresh = null;
    }

    /* Exige acceso autenticado de gerencia. */
    protected void RequireManager()
    {
        if (!IsManager) throw new InvalidOperationException("Esta operación requiere acceso de gerencia.");
    }

    /* Reemplaza contenido de colección observable. */
    protected static void ReplaceItems<T>(ObservableCollection<T> destination, IEnumerable<T> items)
    {
        destination.Clear();
        foreach (var item in items) destination.Add(item);
    }

    /* Formatea importe monetario en lempiras. */
    protected static string Money(decimal amount) =>
        $"L {amount.ToString("N2", CultureInfo.GetCultureInfo("es-HN"))}";

    /* Obtiene nombre empresarial previamente configurado. */
    protected async Task<ReportIssuer> GetReportIssuerAsync(IConfiguracionService service)
    {
        var company = await service.ObtenerAsync();
        if (string.IsNullOrWhiteSpace(company?.NombreEmpresa))
            throw new InvalidOperationException("Registra el nombre de la empresa en Configuración.");
        return new ReportIssuer(company.NombreEmpresa, company.RTN, company.Direccion, company.Telefono,
            Authentication.UsuarioActual?.Nombre);
    }

    /* Guarda documento mediante diálogo local. */
    protected void ExportReport(ReportDocument document)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Guardar reporte PDF",
            Filter = "PDF institucional (*.pdf)|*.pdf|PDF económico en escala de grises (*.pdf)|*.pdf",
            DefaultExt = ".pdf",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = document.FileName
        };
        if (dialog.ShowDialog() != true) return;
        PdfExportService.Save(document, dialog.FileName, economy: dialog.FilterIndex == 2);
        StatusMessage = $"PDF guardado en {dialog.FileName}";
    }

    /* Imprime documento mediante diálogo local. */
    protected void PrintReport(ReportDocument document)
    {
        StatusMessage = ReportPrintService.Print(document)
            ? "Reporte enviado a la cola de impresión." : "Impresión cancelada.";
    }
}
