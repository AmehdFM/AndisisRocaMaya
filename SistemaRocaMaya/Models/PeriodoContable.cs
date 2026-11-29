namespace SistemaRocaMaya.Models;

/*
Representa intervalos contables identificados por código, fechas y estado operativo.
Atributos:
- PeriodoContableID: Identifica período mediante clave numérica.
- PeriodoContableCodigo: Almacena código identificador del registro.
- Anio: Identifica año del período contable.
- Mes: Identifica mes del período contable.
- FechaInicio: Define fecha inicial del intervalo.
- FechaFin: Define fecha final del intervalo.
- Estado: Indica estado operativo del registro.
Métodos:
Ninguno.
*/
public class PeriodoContable
{
    public int PeriodoContableID { get; set; }
    public string? PeriodoContableCodigo { get; set; }
    public int? Anio { get; set; }
    public int? Mes { get; set; }
    public DateOnly? FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public EstadoPeriodoContable? Estado { get; set; }
}
