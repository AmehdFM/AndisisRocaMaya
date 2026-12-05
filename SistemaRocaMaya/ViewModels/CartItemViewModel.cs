using SistemaRocaMaya.Models;
using CommunityToolkit.Mvvm.ComponentModel;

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
public sealed class CartItemViewModel : ObservableObject
{
    private int _quantity;

    public Producto Product { get; }
    public decimal UnitPrice { get; }
    public string Name => Product.Nombre ?? "";
    public decimal LineTotal => Quantity * UnitPrice;

    public int Quantity
    {
        get => _quantity;
        internal set
        {
            if (SetProperty(ref _quantity, value)) OnPropertyChanged(nameof(LineTotal));
        }
    }

    public CartItemViewModel(Producto product, int quantity, decimal unitPrice)
    {
        Product = product;
        _quantity = quantity;
        UnitPrice = unitPrice;
    }
}
