using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.ViewModels;

/*
Representa productos de compra con sus cantidades y costos.

Atributos:
- Name: Presenta nombre del producto asociado.
- LineTotal: Calcula el importe a partir de la cantidad y el costo unitario.
- Product: Conserva producto asociado al detalle.
- Quantity: Indica cantidad correspondiente al producto.
- UnitCost: Conserva costo unitario del producto.
- SalePrice: Conserva el precio de venta elegido al agregar el producto.

Métodos:
Ninguno.
*/
public sealed record PurchaseEntryViewModel(Producto Product, int Quantity, decimal UnitCost, decimal? SalePrice)
{
    public string Name => Product.Nombre ?? "";
    public decimal LineTotal => Quantity * UnitCost;
}
