using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.ViewModels;

/*
Representa productos seleccionados para venta con sus cantidades y precios.

Atributos:
- Name: Presenta nombre del producto asociado.
- LineTotal: Calcula cantidad por precio unitario.
- Product: Conserva producto asociado al detalle.
- Quantity: Indica cantidad correspondiente al producto.
- UnitPrice: Conserva precio unitario del producto.

Métodos:
Ninguno.
*/
public sealed record CartItemViewModel(Producto Product, int Quantity, decimal UnitPrice)
{
    public string Name => Product.Nombre ?? "";
    public decimal LineTotal => Quantity * UnitPrice;
}
