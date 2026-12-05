# Roca Maya · Fase 7 de migración

## Presentación documental

Los generadores QuestPDF comparten ahora franja institucional, wordmark original, márgenes de 10 mm en Carta, tipografía, filtros impresos, encabezados repetidos y pie «Página X de Y». La primera página identifica la empresa, el período, los datos de contacto configurados, el emisor y la cantidad de registros. La franja de las páginas siguientes es más compacta. Los criterios extensos se imprimen completos al inicio del cuerpo para que el encabezado fijo conserve espacio.

Las tablas alternan filas, mantienen los importes a la derecha con cifras tabulares y conservan los textos de negocio y el orden de los registros. Los totales y notas de cierre se agrupan con la última fila de detalle cuando caben juntos. El gráfico de situación financiera usa los colores aprobados para activos, pasivos y patrimonio. El modo económico usa grises y contornos reconocibles.

El diálogo de exportación propone `RocaMaya_<Reporte>_<FechaISO>.pdf` y permite elegir PDF institucional o económico. Se conservan el reemplazo temporal seguro y la confirmación del diálogo al sobrescribir. La impresión WPF mantiene orientación, selección de páginas y área imprimible. Cuando el controlador anuncia grises o monocromo en el ticket de impresión, se rasteriza la variante económica a 300 DPI. Excel y la vista previa independiente carecen de una ruta en la línea base.

## Criterios y salidas conservados

| Salida | Criterios que figuran en el documento |
| --- | --- |
| Ventas y abonos por turno | Apertura seleccionada por mes, fechas y horas de la sesión. Conserva factura, producto, tipo de pago, abonos y resumen de caja. |
| Antigüedad de cuentas por cobrar | Fecha de corte y búsqueda por cliente, con saldo y tramos de vencimiento. |
| Historial de compras por proveedor | Proveedor, intervalo y búsqueda de producto, con costos, variación y acumulado. |
| Kardex PEPS | Código, producto y fechas aplicadas, con movimientos y costo y valor de existencia. |
| Indicadores financieros | Período consultado y unidades de cada indicador. |
| Libro diario | Período, asientos, cuentas y cargos/abonos. |
| Libro mayor | Cuenta y período, con Debe, Haber y saldo. |
| Estado de resultados | Período, cuentas y totales de ingresos, costos, gastos y utilidad. |
| Estado de situación financiera | Corte, grupos, saldos, diferencia contable y distribución gráfica. |

PDF e impresión usan las filas y criterios de la última consulta aplicada que se muestra, aunque el usuario edite un filtro después. Cuando todavía no hay resultados aplicados para esa pantalla o sección, la salida directa usa los criterios vigentes, como en la línea base. En Kardex se descarta la consulta aplicada al seleccionar otro producto. Las consultas de dominio, los controles de permiso y las fórmulas originales se conservan.

## Verificación

- Compilación cruzada WPF con SDK .NET 8.0.422, cero errores y cero advertencias. Las siete pruebas del generador de tokens pasan.
- Los comandos reales emitieron las nueve salidas con servicios y datos sintéticos. Se cotejó con extracción de texto que las salidas conservan filtros y valores esperados incluso al editar filtros sin actualizar. También se probó la exportación directa y el documento entregado al adaptador de impresión con un doble de WPF.
- QuestPDF generó documentos Carta vertical y horizontal, consultas vacías y el gráfico financiero. Un reporte de 180 registros conservó cada fila una sola vez en 15 páginas, encabezados y pie repetidos, importes largos y negativos, y la última fila junto a los totales. `pdffonts` confirmó que Noto Sans regular y negrita se incrustaron en Linux. El código prefiere Segoe UI si está disponible, seguido de Noto Sans y de Lato entregada con QuestPDF.
- La variante económica conservó el texto y la paginación del PDF institucional. Se verificó una imagen rasterizada a 300 DPI con canales de gris idénticos.
- Pendiente la prueba en Windows del diálogo nativo, las opciones de papel, color, rango y área imprimible con un controlador real. Segoe UI queda pendiente de comprobación en ese entorno.
