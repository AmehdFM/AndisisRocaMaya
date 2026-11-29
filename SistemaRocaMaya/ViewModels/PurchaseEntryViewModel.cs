using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.ViewModels;

/*
Representa productos de compra con cantidades, costos e impuestos asociados.

Atributos:
- Name: Presenta nombre del producto asociado.
- LineTotal: Calcula importe total incluyendo impuesto.
- Product: Conserva producto asociado al detalle.
- Quantity: Indica cantidad correspondiente al producto.
- UnitCost: Conserva costo unitario del producto.
- Tax: Conserva impuesto aplicado al detalle.

Métodos:
Ninguno.
*/
public sealed record PurchaseEntryViewModel(Producto Product, int Quantity, decimal UnitCost, decimal Tax)
{
    public string Name => Product.Nombre ?? "";
    public decimal LineTotal => Quantity * UnitCost + Tax;
}
