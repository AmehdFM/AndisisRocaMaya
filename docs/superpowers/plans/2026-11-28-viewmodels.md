# Refactorización de ViewModels

Objetivo: reemplazar el estado de demostración y la lógica de negocio en los ViewModels por coordinación directa de los servicios EF aprobados.

Restricciones: sin comentarios en C#, sin repositorios ni contenedor de dependencias nuevo, sin compilación ni ejecución del proyecto. Modificar únicamente ViewModels y documentación. Las vistas, code-behind y composición de la aplicación se adaptarán después; no conservar adaptadores al modelo eliminado para ocultar esa tarea pendiente.

- [x] Crear una base mínima para notificaciones, estado ocupado, errores, sustitución de listas y salida de reportes; usar CommunityToolkit.Mvvm existente.
- [x] Implementar acceso, configuración y catálogos mediante interfaces de servicio inyectadas por constructor.
- [x] Refactorizar Caja, compras, inventario, ventas y créditos; no duplicar PEPS, cálculo de deuda o asientos.
- [x] Refactorizar resumen y contabilidad como consultas; coordinar generación/exportación/impresión desde un comando.
- [x] Simplificar navegación a sección y ViewModel activo; actualizar al entrar a cada sección.
- [x] Eliminar FiadoViewModel y ClientesAbonosViewModel: sus operaciones pertenecen a PosViewModel y CreditsViewModel.
- [x] Revisar firmas, sintaxis y ausencia de referencias anteriores sin ejecutar; realizar revisión independiente.

Decisiones: clases existentes conservan sus nombres; propiedades de listas y comandos se mantienen cuando siguen teniendo sentido. Los modelos internos usan sus nuevos campos en español. Las fechas de filtros enlazables a DatePicker usan DateTime y se convierten a DateOnly al consultar servicios. Ningún constructor consulta la base ni inicia tareas. Los comandos controlan errores y estado ocupado. Los formularios de edición usan copias para no modificar entidades rastreadas antes de guardar. La selección dispara una consulta solo mediante un comando explícito, evitando tareas sin esperar en setters. No se infieren impuestos ni plazos de crédito; son entradas explícitas. Los permisos de gerencia y las opciones de empleado se comprueban antes de las acciones sensibles; el código de autorización se valida por operación.

Resultado: quince archivos C# (once ViewModels existentes refactorizados, acceso nuevo, base mínima y dos tipos de filas). Sin referencias al almacén de demostración, roles o modelos eliminados. Sintaxis revisada con Roslyn, setenta llamadas a contratos comprobadas por nombre y setenta y un comandos sin nombres duplicados por clase, sin compilación. La revisión independiente detectó auto-desactivación de la sesión y aplicación de resultados a selecciones ya cambiadas; ambos defectos se corrigieron y el revisor confirmó las correcciones. Integración pendiente descrita en docs/viewmodels.md.
