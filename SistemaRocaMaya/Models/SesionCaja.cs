namespace SistemaRocaMaya.Models;

/*
Representa sesiones operativas de caja incluyendo apertura, cierre y conciliación.
Atributos:
- SesionCajaID: Identifica sesión mediante clave numérica.
- SesionCajaCodigo: Almacena código identificador del registro.
- Fecha: Registra fecha de esta operación.
- HoraApertura: Registra hora de apertura operativa.
- HoraCierre: Registra hora de cierre operativo.
- MontoInicial: Almacena efectivo inicial de caja.
- TotalVentasContado: Acumula ventas cobradas al contado.
- TotalOtrosIngresos: Acumula ingresos adicionales de caja.
- TotalEgresos: Acumula salidas monetarias de caja.
- MontoEsperado: Indica efectivo esperado al cierre.
- MontoRealContado: Registra efectivo contado al cierre.
- Diferencia: Compara efectivo esperado contra contado.
- Estado: Indica estado operativo del registro.
Métodos:
Ninguno.
*/
public class SesionCaja
{
    public int SesionCajaID { get; set; }
    public string? SesionCajaCodigo { get; set; }
    public DateOnly? Fecha { get; set; }
    public TimeOnly? HoraApertura { get; set; }
    public TimeOnly? HoraCierre { get; set; }
    public decimal? MontoInicial { get; set; }
    public decimal? TotalVentasContado { get; set; }
    public decimal? TotalOtrosIngresos { get; set; }
    public decimal? TotalEgresos { get; set; }
    public decimal? MontoEsperado { get; set; }
    public decimal? MontoRealContado { get; set; }
    public decimal? Diferencia { get; set; }
    public EstadoSesionCaja? Estado { get; set; }
}
