namespace SistemaRocaMaya.Models;

/*
Define modalidades disponibles para clasificar pagos al contado o crédito.
Atributos:
- Contado: Identifica pago inmediato sin financiación.
- Credito: Identifica pago diferido mediante financiación.
Métodos:
Ninguno.
*/
public enum TipoPago
{
    Contado,
    Credito
}
