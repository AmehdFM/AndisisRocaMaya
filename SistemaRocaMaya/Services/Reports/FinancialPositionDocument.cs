using QuestPDF.Fluent;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Reports;

/// <summary>Situación financiera resumida en una página.</summary>
public class FinancialPositionDocument(ReportIssuer issuer, DateOnly cutoff, SituacionFinancieraReporte result)
    : SummaryReportDocument(issuer, "Estado de situación financiera", $"Corte al {cutoff:dd/MM/yyyy}")
{
    protected override void ComposeSummary(ColumnDescriptor column, ReportAppearance appearance)
    {
        var assets = result.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Activo)
            .Select(account => (account.Nombre, account.ClavePlan, Amount: account.Debe - account.Haber))
            .Where(item => item.Amount > 0m).OrderByDescending(item => item.Amount).ToArray();
        var current = assets.Where(item => item.ClavePlan.StartsWith("11", StringComparison.Ordinal)).Sum(item => item.Amount);
        var debtShare = result.Activos > 0m ? result.Pasivos / result.Activos * 100m : 0m;
        Cards(column, appearance,
        [
            new("Activos", FormatMoney(result.Activos), $"Corriente {FormatMoney(current)} · no corriente {FormatMoney(result.Activos - current)}"),
            new("Pasivos", FormatMoney(result.Pasivos), "Lo que se debe"),
            new("Patrimonio", FormatMoney(result.Patrimonio), "Lo que es del propietario")
        ]);

        var paragraphs = new List<string>();
        if (result.Activos <= 0m)
            paragraphs.Add(result.Pasivos > 0m ? "Al corte, el negocio tiene deudas y no registra bienes." : "No hay saldos registrados al corte.");
        else
        {
            paragraphs.Add($"Al {cutoff:dd/MM/yyyy}, el negocio tiene {FormatMoney(result.Activos)} en bienes y derechos: " +
                string.Join(", ", assets.Take(4).Select(item => $"{item.Nombre} {FormatMoney(item.Amount)} ({item.Amount / result.Activos * 100m:N0} %)")) + ".");
            paragraphs.Add(result.Pasivos > 0m
                ? $"Las deudas suman {FormatMoney(result.Pasivos)}: el {debtShare:N1} % de lo que tiene el negocio está financiado con deuda y el resto es del propietario. " +
                  $"Por cada L 1 de deuda hay L {result.Activos / result.Pasivos:N2} en bienes."
                : "El negocio no tiene deudas registradas: todo lo que tiene es del propietario.");
            paragraphs.Add(debtShare switch
            {
                <= 30m => "Es un nivel de deuda bajo; basta con mantenerlo y vigilar la capacidad de pago.",
                <= 60m => "Es un nivel alto pero manejable; conviene controlar los vencimientos y el flujo de efectivo antes de endeudarse más.",
                <= 100m => "Es un nivel muy alto; lo recomendable es reducir deudas antes de asumir nuevas.",
                _ => "Hay más deudas que bienes; es prioritario reducir pasivos y revisar la liquidez."
            });
        }
        Section(column, appearance, "Resumen al corte", paragraphs);
        Section(column, appearance, "Cómo leerlo",
        [
            "Los activos son lo que el negocio tiene, los pasivos lo que debe y el patrimonio lo que pertenece al propietario. " +
            "Siempre deben cuadrar: activos = pasivos + patrimonio." +
            (result.Diferencia == 0m ? " Al corte los saldos cuadran." : $" Al corte hay una diferencia de {FormatMoney(result.Diferencia)} que debe revisarse en los asientos.")
        ]);

        Charts(column, Chart(appearance, FinancialCharts.Position(result)), Chart(appearance, FinancialCharts.AssetBreakdown(result)),
            Chart(appearance, FinancialCharts.Financing(result)), Chart(appearance, FinancialCharts.LiabilityEquityBreakdown(result)));
    }
}
