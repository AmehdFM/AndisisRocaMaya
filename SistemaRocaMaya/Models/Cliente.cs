namespace SistemaRocaMaya.Models;

/*
Representa clientes registrados mediante identificación, nombre, teléfono y clasificación comercial.
Atributos:
- ClienteID: Identifica cliente mediante clave numérica.
- ClienteCodigo: Almacena código identificador del registro.
- TipoCliente: Distingue personas individuales de empresas.
- Nombre: Almacena nombre descriptivo del registro.
- Identificacion: Almacena identificación presentada por cliente.
- Telefono: Almacena teléfono de contacto registrado.
Métodos:
Ninguno.
*/
public class Cliente
{
    public int ClienteID { get; set; }
    public string? ClienteCodigo { get; set; }
    public TipoCliente? TipoCliente { get; set; }
    public string? Nombre { get; set; }
    public string? Identificacion { get; set; }
    public string? Telefono { get; set; }
}
