namespace SistemaRocaMaya.Models;

/*
Representa proveedores comerciales mediante identificación, nombre, registro tributario y contacto.
Atributos:
- ProveedorID: Identifica proveedor mediante clave numérica.
- ProveedorCodigo: Almacena código identificador del registro.
- Nombre: Almacena nombre descriptivo del registro.
- RTN: Almacena número tributario del registro.
- Telefono: Almacena teléfono de contacto registrado.
- Correo: Almacena correo electrónico del proveedor.
Métodos:
Ninguno.
*/
public class Proveedor
{
    public int ProveedorID { get; set; }
    public string? ProveedorCodigo { get; set; }
    public string? Nombre { get; set; }
    public string? RTN { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
}
