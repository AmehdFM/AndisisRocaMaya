using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.ViewModels;

/*
Representa productos seleccionados para venta, incluyendo cantidades, precios e impuestos.

Atributos:
- Name: Presenta nombre del producto asociado.
- LineTotal: Calcula importe total incluyendo impuesto.
- Product: Conserva producto asociado al detalle.
- Quantity: Indica cantidad correspondiente al producto.
- UnitPrice: Conserva precio unitario del producto.
- Tax: Conserva impuesto aplicado al detalle.

Métodos:
Ninguno.
*/
public sealed record CartItemViewModel(Producto Product, int Quantity, decimal UnitPrice, decimal Tax)
{
    public string Name => Product.Nombre ?? "";
    public decimal LineTotal => Quantity * UnitPrice + Tax;
}
