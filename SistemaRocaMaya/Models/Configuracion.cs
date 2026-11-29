namespace SistemaRocaMaya.Models;

/*
Conserva parámetros empresariales, tributarios, contables y permisos operativos del sistema.
Atributos:
- ConfiguracionID: Identifica configuración mediante clave numérica.
- NombreEmpresa: Almacena nombre comercial empresarial configurado.
- RTN: Almacena número tributario del registro.
- Telefono: Almacena teléfono de contacto registrado.
- Direccion: Almacena dirección física empresarial configurada.
- PorcentajeISV: Define porcentaje tributario sobre ventas.
- TipoPeriodoContable: Define duración configurada del período.
- CodigoAccesoEmpleadoHash: Conserva resumen criptográfico del acceso.
- PermitirEmpleadoAbrirCaja: Permite apertura sin autorización adicional.
- PermitirEmpleadoCobrarCredito: Permite abonos sin autorización adicional.
- CodigoAutorizacionOperacionHash: Conserva resumen criptográfico de autorización.
Métodos:
Ninguno.
*/
public class Configuracion
{
    public int ConfiguracionID { get; set; }
    public string? NombreEmpresa { get; set; }
    public string? RTN { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public decimal? PorcentajeISV { get; set; }
    public TipoPeriodoContable? TipoPeriodoContable { get; set; }
    public string? CodigoAccesoEmpleadoHash { get; set; }
    public bool? PermitirEmpleadoAbrirCaja { get; set; }
    public bool? PermitirEmpleadoCobrarCredito { get; set; }
    public string? CodigoAutorizacionOperacionHash { get; set; }
}
