namespace SistemaRocaMaya.Models;

/*
Representa cuentas contables jerárquicas según tipo, naturaleza y disponibilidad operativa.
Atributos:
- CuentaContableID: Identifica cuenta mediante clave numérica.
- CuentaPadreID: Identifica cuenta contable jerárquicamente superior.
- CuentaContableCodigo: Almacena código identificador del registro.
- ClavePlan: Identifica la clasificación en el plan contable.
- Nombre: Almacena nombre descriptivo del registro.
- TipoCuenta: Clasifica cuenta por categoría contable.
- Naturaleza: Indica orientación deudora o acreedora.
- EsCuentaSistema: Identifica cuentas contables del sistema.
- Activa: Indica disponibilidad operativa del registro.
Métodos:
Ninguno.
*/
public class CuentaContable
{
    public int CuentaContableID { get; set; }
    public int? CuentaPadreID { get; set; }
    public string? CuentaContableCodigo { get; set; }
    public string? ClavePlan { get; set; }
    public string? Nombre { get; set; }
    public TipoCuenta? TipoCuenta { get; set; }
    public NaturalezaCuenta? Naturaleza { get; set; }
    public bool? EsCuentaSistema { get; set; }
    public bool? Activa { get; set; }
}
