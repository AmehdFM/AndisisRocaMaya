namespace SistemaRocaMaya.Models;

/*
Representa los abonos realizados sobre intereses y capital del crédito.
Atributos:
- AbonoCreditoID: Identifica abono mediante clave numérica.
- CreditoID: Identifica crédito mediante clave numérica.
- Fecha: Registra fecha de esta operación.
- MontoTotal: Almacena importe total del abono.
- AbonoInteres: Almacena importe destinado a intereses.
- AbonoCapital: Almacena importe destinado al capital.
Métodos:
Ninguno.
*/
public class AbonoCredito
{
    public int AbonoCreditoID { get; set; }
    public int? CreditoID { get; set; }
    public DateTime? Fecha { get; set; }
    public decimal? MontoTotal { get; set; }
    public decimal? AbonoInteres { get; set; }
    public decimal? AbonoCapital { get; set; }
}
