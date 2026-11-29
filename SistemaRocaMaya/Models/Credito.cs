namespace SistemaRocaMaya.Models;

/*
Representa créditos comerciales con capital, intereses, fechas, saldo y estado.
Atributos:
- CreditoID: Identifica crédito mediante clave numérica.
- ClienteID: Identifica cliente mediante clave numérica.
- FacturaVentaID: Identifica factura de venta asociada.
- CreditoCodigo: Almacena código identificador del registro.
- MontoCapital: Almacena capital original del crédito.
- TasaInteres: Define tasa aplicada al crédito.
- SaldoCapital: Almacena capital pendiente de cobro.
- SaldoInteres: Almacena intereses pendientes de cobro.
- FechaInicio: Define fecha inicial del intervalo.
- FechaVencimiento: Define fecha límite del crédito.
- Estado: Indica estado operativo del registro.
Métodos:
Ninguno.
*/
public class Credito
{
    public int CreditoID { get; set; }
    public int? ClienteID { get; set; }
    public int? FacturaVentaID { get; set; }
    public string? CreditoCodigo { get; set; }
    public decimal? MontoCapital { get; set; }
    public decimal? TasaInteres { get; set; }
    public decimal? SaldoCapital { get; set; }
    public decimal? SaldoInteres { get; set; }
    public DateOnly? FechaInicio { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public EstadoCredito? Estado { get; set; }
}
