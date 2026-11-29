namespace SistemaRocaMaya.Models;

/*
Define categorías contables aplicables a activos, pasivos, patrimonio y resultados.
Atributos:
- Activo: Clasifica recursos económicos del negocio.
- Pasivo: Clasifica obligaciones económicas del negocio.
- Patrimonio: Clasifica recursos propios del negocio.
- Ingreso: Clasifica entradas económicas del negocio.
- Costo: Clasifica costos comerciales del negocio.
- Gasto: Clasifica desembolsos operativos del negocio.
Métodos:
Ninguno.
*/
public enum TipoCuenta
{
    Activo,
    Pasivo,
    Patrimonio,
    Ingreso,
    Costo,
    Gasto
}
