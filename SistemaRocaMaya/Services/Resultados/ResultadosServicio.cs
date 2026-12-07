using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Resultados;

public sealed record VentaSesion(int FacturaVentaID, string Factura, DateTime? Fecha, string Cliente, string Producto,
    int? Cantidad, decimal? Precio, decimal Total, string TipoPago, decimal? TotalFactura = null, string? FolioExterno = null)
{
    public ReferenciaDocumento Referencia => ReferenciaDocumento.CrearVenta(FacturaVentaID, Factura, FolioExterno);
}

/*
Representa cantidades consumidas desde entradas antiguas con su costo unitario.
Atributos:
- FacturaCompraDetalleID: Identificador del detalle comprado asociado.
- Cantidad: Número de unidades del producto.
- CostoUnitario: Importe individual por unidad adquirida.
Métodos:
Ninguno.
*/
public sealed record ConsumoPeps(int FacturaCompraDetalleID, int Cantidad, decimal CostoUnitario);

/*
Representa movimientos contables individuales incluyendo cuenta, naturaleza, cargos y abonos.
Atributos:
- AsientoContableID: Identificador del asiento contable asociado.
- Fecha: Fecha correspondiente al movimiento registrado.
- Codigo: Código identificador del registro asociado.
- Descripcion: Descripción explicativa del movimiento contable.
- CuentaContableID: Identificador de cuenta contable asociada.
- CuentaCodigo: Código identificador de cuenta contable.
- CuentaNombre: Nombre descriptivo de cuenta contable.
- TipoCuenta: Clasificación financiera de cuenta contable.
- Naturaleza: Naturaleza deudora o acreedora asignada.
- Debe: Importe debitado en cuenta contable.
- Haber: Importe acreditado en cuenta contable.
Métodos:
Ninguno.
*/
public sealed record FilaDiario(int AsientoContableID, DateTime Fecha, string Codigo,
    string Descripcion, int CuentaContableID, string CuentaCodigo, string CuentaNombre,
    TipoCuenta TipoCuenta, NaturalezaCuenta Naturaleza, decimal Debe, decimal Haber)
{
    public string ClavePlan { get; init; } = "";
    public string? FolioFactura { get; init; }
    public bool EsVenta { get; init; }
    public ReferenciaDocumento Referencia => ReferenciaDocumento.Crear("Asiento", AsientoContableID, Codigo, "ASI-");
}

/*
Representa movimientos cronológicos individuales con sus importes y saldo acumulado.
Atributos:
- Fecha: Fecha correspondiente al movimiento registrado.
- Codigo: Código identificador del registro asociado.
- Descripcion: Descripción explicativa del movimiento contable.
- Debe: Importe debitado en cuenta contable.
- Haber: Importe acreditado en cuenta contable.
- Saldo: Importe pendiente o acumulado calculado.
Métodos:
Ninguno.
*/
public sealed record FilaMayor(DateTime? Fecha, string Codigo, string Descripcion,
    decimal Debe, decimal Haber, decimal Saldo, int? AsientoContableID = null)
{
    public ReferenciaDocumento Referencia => ReferenciaDocumento.Crear("Asiento", AsientoContableID, Codigo, "ASI-");
    public string ConceptoVisible => Fecha.HasValue ? Descripcion : $"{Descripcion} · L {Saldo:N2}";
}

/*
Representa movimientos cronológicos del inventario con existencias y valor acumulado.
Atributos:
- Fecha: Fecha correspondiente al movimiento registrado.
- Referencia: Documento asociado al movimiento registrado.
- Entrada: Cantidad incorporada al inventario disponible.
- Salida: Cantidad retirada del inventario disponible.
- CostoUnitario: Importe individual por unidad adquirida.
- Existencia: Cantidad disponible tras movimiento registrado.
- ValorExistencia: Valor acumulado del inventario disponible.
Métodos:
Ninguno.
*/
public sealed record FilaKardex(DateTime Fecha, ReferenciaDocumento Referencia, int Entrada, int Salida,
    decimal CostoUnitario, int Existencia, decimal ValorExistencia)
{
    public decimal CostoEntrada => Entrada == 0 ? 0m : CostoUnitario;
    public decimal TotalEntrada => Entrada * CostoUnitario;
    public decimal CostoSalida => Salida == 0 ? 0m : CostoUnitario;
    public decimal TotalSalida => Salida * CostoUnitario;
    public decimal CostoExistencia => Existencia == 0 ? 0m : ValorExistencia / Existencia;
    public decimal TotalExistencia => Existencia == 0 ? 0m : ValorExistencia;
}

/*
Agrupa importes contables por cuenta calculando saldos según naturaleza registrada.
Atributos:
- CuentaContableID: Identificador de cuenta contable asociada.
- Codigo: Código identificador del registro asociado.
- Nombre: Nombre descriptivo del elemento representado.
- TipoCuenta: Clasificación financiera de cuenta contable.
- Naturaleza: Naturaleza deudora o acreedora asignada.
- Debe: Importe debitado en cuenta contable.
- Haber: Importe acreditado en cuenta contable.
- Saldo: Importe pendiente o acumulado calculado.
Métodos:
Ninguno.
*/
public sealed record SaldoCuentaReporte(int CuentaContableID, string Codigo, string ClavePlan, string Nombre,
    TipoCuenta TipoCuenta, NaturalezaCuenta Naturaleza, decimal Debe, decimal Haber, decimal Saldo);

/*
Resume ingresos, costos y gastos para determinar utilidad neta empresarial.
Atributos:
- Cuentas: Saldos detallados por cuenta contable.
- Ingresos: Importe acumulado de ingresos registrados.
- Costos: Importe acumulado de costos registrados.
- Gastos: Importe acumulado de gastos registrados.
- UtilidadNeta: Resultado descontando costos y gastos.
Métodos:
Ninguno.
*/
public sealed record EstadoResultadosReporte(IReadOnlyList<SaldoCuentaReporte> Cuentas,
    decimal Ingresos, decimal Costos, decimal Gastos, decimal UtilidadNeta);

/*
Resume activos, pasivos y patrimonio verificando el equilibrio contable acumulado.
Atributos:
- Cuentas: Saldos detallados por cuenta contable.
- Activos: Importe acumulado de recursos empresariales.
- Pasivos: Importe acumulado de obligaciones empresariales.
- Patrimonio: Capital empresarial incluyendo resultados acumulados.
- ResultadoAcumulado: Resultado histórico incorporado al patrimonio.
- Diferencia: Descuadre calculado entre componentes patrimoniales.
Métodos:
Ninguno.
*/
public sealed record SituacionFinancieraReporte(IReadOnlyList<SaldoCuentaReporte> Cuentas,
    decimal Activos, decimal Pasivos, decimal Patrimonio, decimal ResultadoAcumulado, decimal Diferencia);

/*
Distribuye saldos crediticios pendientes por cliente según días de vencimiento.
Atributos:
- ClienteID: Identificador del cliente del crédito.
- ClienteNombre: Nombre del cliente del crédito.
- CreditoID: Identificador del crédito comercial asociado.
- FechaVencimiento: Fecha límite opcional para liquidar crédito.
- Saldo: Importe pendiente o acumulado calculado.
- DiasMora: Días transcurridos desde vencimiento crediticio.
- Vigente: Saldo sin días de mora.
- Mora1A30: Saldo vencido hasta treinta días.
- Mora31A60: Saldo clasificado hasta sesenta días.
- Mora61A90: Saldo clasificado hasta noventa días.
- MoraMayor90: Saldo vencido superando noventa días.
Métodos:
Ninguno.
*/
public sealed record AntiguedadSaldo(int ClienteID, string ClienteNombre, int CreditoID,
    DateOnly? FechaVencimiento, decimal Saldo, int DiasMora, decimal Vigente,
    decimal Mora1A30, decimal Mora31A60, decimal Mora61A90, decimal MoraMayor90);

/*
Representa una medida financiera calculada con nombre, valor y unidad.
Atributos:
- Nombre: Nombre descriptivo del elemento representado.
- Valor: Valor calculado del indicador financiero.
- Unidad: Unidad expresiva del indicador financiero.
Métodos:
Ninguno.
*/
public sealed record IndicadorFinanciero(string Nombre, decimal? Valor, string Unidad);

/*
Representa compras históricas por proveedor comparando costos unitarios entre adquisiciones.
Atributos:
- FacturaCompraID: Identificador de factura comprada asociada.
- FacturaCodigo: Código identificador de factura comprada.
- Fecha: Fecha correspondiente al movimiento registrado.
- ProductoID: Identificador del producto comercial adquirido.
- ProductoNombre: Nombre del producto comercial adquirido.
- Cantidad: Número de unidades del producto.
- CostoUnitario: Importe individual por unidad adquirida.
- CostoAnterior: Costo unitario previamente registrado disponible.
- VariacionPorcentual: Cambio porcentual respecto costo anterior.
- Total: Importe total de compra detallada.
Métodos:
Ninguno.
*/
public sealed record HistorialCompraProveedor(int FacturaCompraID, string FacturaCodigo,
    DateTime Fecha, int ProductoID, string ProductoNombre, int Cantidad,
    decimal CostoUnitario, decimal? CostoAnterior, decimal? VariacionPorcentual, decimal Total)
{
    public int? ProveedorID { get; init; }
    public string ProveedorNombre { get; init; } = "";
    public TipoPago? TipoPago { get; init; }

    public string? FolioExterno { get; init; }
    public ReferenciaDocumento Referencia => ReferenciaDocumento.Crear("Compra", FacturaCompraID, FacturaCodigo, "COM-", FolioExterno);
}
