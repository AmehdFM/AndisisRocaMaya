# Roca Maya · Fase 6 de migración

La migración aplica [los recursos compartidos de pantalla](../SistemaRocaMaya/Assets/ModulePresentation.xaml) a los módulos pendientes. [Clientes](RocaMaya_Migracion_Fase3.md) conserva el patrón piloto. Los botones y filtros compactos, la tipografía, las superficies y la selección de tablas usan tokens aprobados. La aplicación sigue usando el logotipo original y las consultas y comandos existentes.

| Pantalla | Aplicación del estándar | Comportamiento cotejado |
| --- | --- | --- |
| Inicio de sesión | Entradas LG, foco sin redimensionar el campo y crema concentrada en el área de marca. | Acceso de Gerencia y Empleado, mostrar contraseña, Enter, código y reintento de preparación. |
| Proveedores | Encabezado con marca, selector alternado, fechas que pueden pasar a otra línea e historial en tabla de solo lectura. | Búsqueda, selección, alta/edición, fechas y consulta. El historial conserva factura, fecha, pago y total en el orden original. |
| Inventario y Kardex | Campo compacto, lista de productos alternada y movimientos en tabla de solo lectura. | Visibilidad por rol, búsqueda con Enter, selección, alta/edición y fechas. Kardex conserva fecha, entrada, salida, existencia y referencia. Exportar e Imprimir siguen disponibles donde correspondían. |
| Configuración | Encabezado compartido, campos y tabla de usuarios con estilos de módulo. | Datos de empresa, campos de usuario, permisos, activación, contraseña, códigos y guardado. |
| Caja/POS | Encabezado compacto, búsqueda común, total destacado y nombre accesible para quitar una línea. | Apertura/cierre, carrito, cantidad y existencias, métodos de pago, alta de cliente y confirmaciones. Los valores, cálculos y eventos de cobro siguen en sus rutas originales. |
| Ventas por turno | Filtro y acciones adaptables, tabla compacta y un contenedor para los cuatro importes del turno. | Selector de mes y apertura, detalle de facturas/productos/abonos, fondo inicial, efectivo, esperado, contado, PDF e impresión. |
| Compras | Búsquedas y formulario con recursos compartidos, registros y consulta con columnas numéricas alineadas. | Proveedor, fecha, pago, cantidad, costo, impuesto, alta/quitar líneas, compra e historial con sus PDF e impresión. |
| Crédito | Encabezado, búsqueda, botones y tablas compartidos para Gerencia y Empleado. | Selección de clientes y créditos, abono, alcance del turno, permisos, filtro de corte y búsqueda de antigüedad, PDF e impresión. |
| Contabilidad | Encabezados compactos, importes completos, tablas de solo lectura, KPI compartidos y gráficos con familias de color aprobadas. La leyenda superior distingue la serie mensual del umbral cuando ambos se dibujan. | Período, cuenta, fecha de corte, cinco secciones, columnas, montos y series vigentes. Se conservaron los bindings de los totales y los comandos de Actualizar, PDF e Imprimir. |

Las tablas del piloto Clientes usan paginación. Los otros listados de este lote conservan el desplazamiento de sus consultas y detalles. Las tablas de detalle que sustituyen listas mantienen el orden de servicio. Los importes en las tablas adaptan su ancho al contenido con un mínimo de 112 DIP. El desplazamiento horizontal queda disponible cuando las columnas completas superan el área visible.

## Verificación

- Compilación cruzada WPF con SDK .NET 8.0.422, cero errores y cero advertencias. Las siete pruebas del generador y la comprobación de archivos generados pasaron.
- Comparación estática con el commit de fase 5 de nombres, comandos, eventos, filtros, bindings, formatos monetarios, columnas, acciones de exportación/impresión y propiedades de lectura. Se cotejó que las restricciones de lectura de Contabilidad siguen aplicándose por estilo.
- Se ejecutó el código de dibujo de Contabilidad con ScottPlot y datos sintéticos en Linux. Se generó un PNG y se comprobó la presencia del umbral y una única leyenda superior después de redibujar. Una sola serie y la ausencia de datos conservaron sus comportamientos.
- Los ViewModels, servicios, modelos, base de datos y generadores de documentos conservan el mismo código y datos versionados de la fase 5.

**Pendiente en Windows** · Comparar capturas en los tamaños y DPI de referencia. Ejecutar con datos aislados los flujos de Caja, Compras, Crédito y Contabilidad. Contrastar filas, filtros, importes completos y totales de pantalla con la fase 5, incluyendo cero, valores altos, datos vacíos y desplazamiento. Validar foco y navegación en los controles de fecha, modales y selección. La fase 7 se dedicará a la presentación documental con QuestPDF y a sus salidas.
