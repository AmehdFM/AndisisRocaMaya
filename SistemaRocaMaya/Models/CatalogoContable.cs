namespace SistemaRocaMaya.Models;

internal static class CatalogoContable
{
    public const string Caja = "1101";
    public const string Clientes = "1102";
    public const string Inventario = "1103";
    public const string IsvCreditoFiscal = "1104";
    public const string InteresesPorCobrar = "1106";
    public const string Proveedores = "2101";
    public const string IsvDebitoFiscal = "2102";
    public const string CapitalSocial = "3101";
    public const string UtilidadesRetenidas = "3104";
    public const string Ventas = "4101";
    public const string IngresosPorIntereses = "4102";
    public const string OtrosIngresos = "4104";
    public const string CostoVentas = "5101";
    public const string GastosOperativos = "61";

    public static readonly CuentaDelCatalogo[] Cuentas =
    [
        new(Caja, "Caja General", TipoCuenta.Activo),
        new(Clientes, "Cuentas por Cobrar", TipoCuenta.Activo),
        new(InteresesPorCobrar, "Intereses por Cobrar", TipoCuenta.Activo),
        new(Inventario, "Inventario", TipoCuenta.Activo),
        new(IsvCreditoFiscal, "ISV Crédito Fiscal", TipoCuenta.Activo),
        new(Proveedores, "Cuentas por Pagar", TipoCuenta.Pasivo),
        new(IsvDebitoFiscal, "ISV Débito Fiscal", TipoCuenta.Pasivo),
        new(CapitalSocial, "Capital Social", TipoCuenta.Patrimonio),
        new(UtilidadesRetenidas, "Utilidades Retenidas", TipoCuenta.Patrimonio),
        new(Ventas, "Ventas", TipoCuenta.Ingreso),
        new(IngresosPorIntereses, "Ingresos por Intereses", TipoCuenta.Ingreso),
        new(OtrosIngresos, "Otros Ingresos", TipoCuenta.Ingreso),
        new(CostoVentas, "Costo de Ventas", TipoCuenta.Costo),
        new(GastosOperativos, "Gastos Operativos", TipoCuenta.Gasto)
    ];

    public static readonly string[] Codigos = Cuentas.Select(cuenta => cuenta.Codigo).ToArray();

    public static readonly string[] GastosOperativosHistoricos =
        ["6101", "6102", "6103", "6104", "6105", "6106", "6107", "6108", "6109"];

    public static bool EsOtroIngreso(string codigo) => codigo is IngresosPorIntereses or OtrosIngresos;

    internal sealed record CuentaDelCatalogo(string Codigo, string Nombre, TipoCuenta Tipo)
    {
        public NaturalezaCuenta Naturaleza => Tipo is TipoCuenta.Activo or TipoCuenta.Costo or TipoCuenta.Gasto
            ? NaturalezaCuenta.Deudora : NaturalezaCuenta.Acreedora;
    }
}
