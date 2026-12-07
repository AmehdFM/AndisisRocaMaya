namespace SistemaRocaMaya.Models;

/*
Representa productos comerciales mediante identificación, nombre, precio, costo y existencias.
Atributos:
- ProductoID: Clave autoincremental y código visible del producto.
- ProductoCodigo: Código anterior conservado para búsquedas históricas.
- Nombre: Almacena nombre descriptivo del registro.
- PrecioVenta: Almacena precio comercial del producto.
- Costo: Almacena costo registrado del producto.
- Cantidad: Almacena cantidad de unidades registradas.
Métodos:
Ninguno.
*/
public class Producto
{
    public int ProductoID { get; set; }
    public string? ProductoCodigo { get; set; }
    public string? Nombre { get; set; }
    public decimal? PrecioVenta { get; set; }
    public decimal? Costo { get; set; }
    public int? Cantidad { get; set; }
    public int? ProveedorID { get; set; }
    public string CodigoVisible => string.IsNullOrWhiteSpace(ProductoCodigo) ? ProductoID.ToString() : ProductoCodigo;
    public bool TieneExistencias => Cantidad > 0;
}
