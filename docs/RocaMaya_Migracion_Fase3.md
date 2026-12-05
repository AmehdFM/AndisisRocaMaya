# Roca Maya · Fase 3 de migración

Piloto de catálogo en **Clientes**, a partir de [la línea base de la fase 1](RocaMaya_Migracion_Fase1.md) y los [recursos de la fase 2](RocaMaya_Migracion_Fase2.md). Clientes mantiene una tabla como contenido principal. Los recursos de indicadores y gráficos quedan disponibles para los módulos que ya manejan esos datos.

## Comparación con la línea base

| Zona | Antes | Piloto |
| --- | --- | --- |
| Encabezado | Margen de página 16×12 DIP, logotipo en caja 108×44 DIP. | Margen 8 DIP, título de 22 DIP y logotipo original a la derecha en 96×40 DIP. |
| Búsqueda | Campo de 38 DIP con búsqueda por Enter. | Campo SM de 28 DIP con etiqueta visible. Conserva el binding y el comando por Enter para nombre, teléfono o identidad/RTN. |
| Resultados | Lista personalizada, encabezado claro de 38 DIP, filas de al menos 46 DIP dentro de un desplazamiento externo. | DataGrid con encabezado fijo, densidad compacta, alternancia, selección lateral de 3 DIP y virtualización. Conserva las cuatro columnas y el orden de consulta. El nombre completo está disponible en el tooltip. |
| Alcance | Desplazamiento por todo el resultado. | Paginación de presentación sobre la consulta completa, con 50 filas por defecto, opciones 25/50/100/250, rango, total y primera/anterior/siguiente/última. Una consulta nueva vuelve a la primera página. |
| Acciones | Crear cliente y Ver; la ficha decide edición o lectura según permisos. | Crear cliente sigue en el encabezado y mantiene el mismo permiso. Ver usa un icono con tooltip y nombre accesible. Enter en una celda de una fila seleccionada abre la misma ficha. |
| Estados | Mensaje del ViewModel y bloqueo mientras se consulta. | Conserva el mensaje y el bloqueo. Hace visible la carga y distingue un catálogo vacío de una búsqueda sin coincidencias. |

La consulta, los modelos, el formulario de ficha, su propietario y las comprobaciones de permisos permanecen en sus rutas originales. El paginador recibe el resultado en memoria y aplica únicamente los límites de la página visible. Clientes carece de salidas PDF, Excel e impresión en la línea base.

## Recursos compartidos

- [CatalogPresentation.xaml](../SistemaRocaMaya/Assets/CatalogPresentation.xaml) aporta estilos explícitos para encabezado, búsqueda, botones primario/secundario y de icono, encabezados, filas y celdas de tabla. Clientes activa estos estilos al combinar el diccionario en su vista.
- [AnalyticsPresentation.xaml](../SistemaRocaMaya/Assets/AnalyticsPresentation.xaml) se puede combinar en los módulos que requieran un contenedor de KPI, etiquetas, valores, comparación, y un contenedor de gráfico con encabezado superior para título y leyenda. Las métricas, tendencias, fuentes de datos y renderizadores de las vistas actuales se conservan durante el piloto.
- El generador deriva los tamaños del logotipo y los márgenes y rellenos direccionales que consume la vista a partir de los mismos tokens aprobados.

## Verificación

- El generador coincide con sus salidas versionadas y sus siete pruebas pasan.
- WPF compila en Linux para Windows con SDK 8.0.422, cero errores y cero advertencias.
- Se ejecutó el paginador del piloto en .NET con 48 combinaciones de cantidad y tamaño, desde 0 hasta 1000 registros. Se verificaron orden, cobertura de todos los registros, rangos, tamaños, límites de navegación y reinicio al cambiar de consulta.
- Se cotejaron estáticamente el comando de búsqueda, la puerta de Gerencia, el retorno a la ficha en modo lectura y las columnas originales.

**Pendiente en Windows** · Capturar el antes y el después en 1024×640 DIP y con DPI elevados. Comprobar foco y teclado, cadenas largas e identificadores completos, y comparar los datos de un mismo filtro en ambos commits. Probar acciones y modal con los permisos reales en una base aislada. La aceptación visual y funcional del piloto requiere esa comprobación antes de reutilizarlo en otras pantallas.
