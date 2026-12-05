# Acceso y ventas por sesión: implementación

> Ejecución directa en esta sesión mediante superpowers:executing-plans.

**Objetivo:** aplicar el diseño aprobado de acceso, navegación por rol y reporte mensual.
**Arquitectura:** conservar WPF/MVVM y los servicios actuales. ReporteService devolverá una factura con sus productos y cantidades agrupados, sin cambiar el esquema.
**Tecnologías:** C#, WPF, Entity Framework Core/SQLite y QuestPDF existentes.
**Diseño:** [Acceso y ventas](../specs/2026-12-04-acceso-y-ventas-design.md).

## Restricciones

Sin dependencias, migraciones, cambios de datos o funciones ajenas al pedido. Código simple, comentarios solo de bloque. Trabajar en la carpeta actual y dejar cambios revisables, sin commit ni push nuevos.

## Tareas

- [x] Probar con SQLite en memoria la inclusión de contado y crédito por sesión antes de cambiar la consulta.
- [x] Añadir el resultado VentaSesion(FacturaVenta Factura, string Productos) y ObtenerVentasSesionAsync(int sesionCajaId). Agrupar cantidades del mismo producto divididas por PEPS; aislar aperturas y respetar el horario de cierre.
- [x] Adaptar SalesViewModel: meses con año, sesiones filtradas, facturas seleccionadas, cuatro importes y PDF coherente. Actualizar la factory y SalesView/code-behind para lista izquierda, tabla derecha y tarjetas inferiores.
- [x] Añadir placeholder y foco únicamente al acceso de empleado. Retirar Dashboard y sus referencias; quitar Caja de gerencia y separar el cierre administrativo del conteo de empleado.
- [x] Actualizar documentación de vistas y ViewModels. Compilar, probar permisos/meses/importes/PDF con datos aislados y renderizar el reporte a 1366 × 768 y al mínimo de 1024 × 640. Revisar el código con un revisor independiente.

## Casos de revisión

Dos aperturas en una fecha; sesión que cruza medianoche; sesión abierta; venta con varios productos o líneas PEPS; mes vacío y mismo mes de distintos años; cambio de mes que limpia el detalle; gerencia que sale con caja abierta sin operarla; entrada vacía que muestra el placeholder sin cambiar la validación de gerente.

## Resultado de verificación

- Compilación de la aplicación y del verificador temporal: 0 errores y 0 advertencias.
- Consulta de contado/crédito: falló con el comportamiento anterior y pasó con la consulta por sesión.
- Sesión abierta durante más de 24 horas: reprodujo la pérdida de un crédito y pasó al usar la siguiente apertura como límite. Como la aplicación exige caja abierta para vender y no guarda fecha de cierre, esa secuencia permite asociar las ventas válidas sin migración.
- 32 comprobaciones en SQLite en memoria y WPF: aperturas repetidas, cruce de medianoche, sesiones largas, cantidades PEPS, meses/años, cuatro importes, roles, salida administrativa, placeholder, foco vacío y formulario de gerente.
- 13 comprobaciones de texto extraído del PDF: facturas, productos, cantidades e importes; el documento conserva la consulta mostrada aunque se registre otra venta después.
- Renderizados inspeccionados: reporte con espacio de contenido correspondiente a 1366 × 768 y 1024 × 640, acceso de empleado y la página PDF generada.
- Revisión independiente: se corrigieron el foco solicitado antes de habilitar el botón, el límite de sesiones largas y la equivalencia pantalla/PDF. Se permite ajustar el folio largo dentro de su celda. Se conserva el nombre original del reporte solicitado.
- Las verificaciones y los archivos de muestra permanecen en obj, ignorado por Git. No se añadieron dependencias ni se alteraron datos del usuario.
