using SistemaRocaMaya.Assets;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Reports;

/*
Presenta situación financiera agrupando cuentas, totales patrimoniales y gráficos comparativos.
Atributos:
- issuer: Identificación empresarial y usuario emisor.
- cutoff: Fecha límite del corte informado.
- result: Situación financiera presentada mediante tablas.
Métodos:
- FinancialPositionDocument(ReportIssuer issuer, DateOnly cutoff, SituacionFinancieraReporte result): Configura tabla de situación financiera.
- CreateRows(SituacionFinancieraReporte result): Construye filas agrupando cuentas patrimoniales.
*/
public class FinancialPositionDocument(ReportIssuer issuer, DateOnly cutoff, SituacionFinancieraReporte result)
    : TableReportDocument(issuer, "Estado de situación financiera", $"Corte: {cutoff:dd/MM/yyyy}",
        [new("Grupo"), new("Código"), new("Cuenta", 2), new("Saldo", 1, true)],
        CreateRows(result), notes: [$"Diferencia contable: {FormatMoney(result.Diferencia)}"],
        chart: new ReportChart("Activos, pasivos y patrimonio",
            ["Activos", "Pasivos", "Patrimonio"],
            [new("Saldo", [result.Activos, result.Pasivos, result.Patrimonio])])
        {
            CategoryColors = [RocaMayaTokens.Color.Chart.Financial.Assets,
                RocaMayaTokens.Color.Chart.Financial.Liabilities, RocaMayaTokens.Color.Chart.Financial.Equity]
        })
{
    public FinancialPositionDocument(string companyName, DateOnly cutoff, SituacionFinancieraReporte result)
        : this(new ReportIssuer(companyName), cutoff, result) { }

    /* Construye filas agrupando cuentas patrimoniales. */
    private static IReadOnlyList<ReportRow> CreateRows(SituacionFinancieraReporte result)
    {
        var rows = new List<ReportRow>();
        foreach (var type in new[] { TipoCuenta.Activo, TipoCuenta.Pasivo, TipoCuenta.Patrimonio })
        {
            foreach (var account in result.Cuentas.Where(account => account.TipoCuenta == type))
            {
                var balance = type == TipoCuenta.Activo ? account.Debe - account.Haber : account.Haber - account.Debe;
                rows.Add(new([type.ToString(), account.Codigo, account.Nombre, FormatMoney(balance)]));
            }
            if (type == TipoCuenta.Patrimonio)
                rows.Add(new(["Patrimonio", "", "Resultado acumulado", FormatMoney(result.ResultadoAcumulado)]));

            var total = type switch
            {
                TipoCuenta.Activo => result.Activos,
                TipoCuenta.Pasivo => result.Pasivos,
                _ => result.Patrimonio
            };
            rows.Add(new(["", "", $"Total {type.ToString().ToLowerInvariant()}", FormatMoney(total)], IsTotal: true));
        }
        rows.Add(new(["", "", "Total pasivos y patrimonio", FormatMoney(result.Pasivos + result.Patrimonio)], IsTotal: true));
        return rows;
    }
}
