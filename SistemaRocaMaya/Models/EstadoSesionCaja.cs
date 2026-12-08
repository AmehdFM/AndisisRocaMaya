namespace SistemaRocaMaya.Models;

/*
Define estados disponibles para identificar sesiones abiertas o cerradas actualmente.
Atributos:
- Abierta: Identifica sesión con caja abierta.
- Cerrada: Identifica sesión con caja cerrada.
Métodos:
Ninguno.
*/
public enum EstadoSesionCaja
{
    Abierta,
    Cerrada,
    CerradaConFaltante,
    CerradaConSobrante
}
