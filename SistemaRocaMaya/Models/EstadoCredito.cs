namespace SistemaRocaMaya.Models;

/*
Define estados disponibles para clasificar créditos según su situación financiera.
Atributos:
- Vigente: Identifica crédito dentro del plazo.
- Vencido: Identifica crédito fuera del plazo.
- Liquidado: Identifica crédito completamente pagado actualmente.
Métodos:
Ninguno.
*/
public enum EstadoCredito
{
    Vigente,
    Vencido,
    Liquidado
}
