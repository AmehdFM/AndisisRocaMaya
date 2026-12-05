# Roca Maya · Fase 8 de calidad

La rama `branding` conserva la versión **0.9.0**. El criterio de [control de calidad aprobado](RocaMaya_DesignSystem_v0.9.0/QualityChecklist.md) exige evidencia en Windows para promover la implementación a 1.0.0.

La tabla de Antigüedad de saldos ahora ocupa la región restante de la pantalla y gestiona su propio desplazamiento. El filtro de corte, la búsqueda y las acciones de PDF e impresión quedan fuera de esa región. En Compras, cada etiqueta de fecha se desplaza junto con su campo cuando la barra pasa a otra línea. Se añadieron nombres accesibles a filtros y selectores existentes. Las fuentes de datos, los cálculos y los comandos conservan su implementación.

## Evidencia reproducible

Desde la raíz del repositorio, con Python 3.10+ y .NET 8:

```sh
python -B -m unittest discover -s tools -v
dotnet run --project tools/RocaMaya.Checks/RocaMaya.Checks.csproj -c Release
dotnet build SistemaRocaMaya.sln -c Release
```

En Linux, ejecutar el build con `-p:EnableWindowsTargeting=true`. La comprobación .NET enlaza el paginador y los generadores de producción y usa solo datos sintéticos. Se ejecuta aparte de la solución WPF.

| Comprobación | Resultado |
| --- | --- |
| Reproducibilidad, tipos y referencias del JSON | Diez pruebas Python correctas, incluidas las del generador, geometrías, contraste y estructura de Antigüedad. |
| Compilación WPF para Windows | `Release` con SDK 8.0.422, cero errores y cero advertencias en compilación cruzada. La solución WPF carece de proyectos de pruebas propios. |
| Catálogo | 48 combinaciones de paginación correctas, de 0 a 1000 registros, con cobertura y orden completos. Incluye cambios de tamaño y navegación a los extremos. |
| QuestPDF | Ambas variantes PDF se generaron con la misma paginación. Se verificó Carta horizontal y vertical, consulta vacía y un gráfico con valores cero y negativos. La comprobación enlaza la marca SVG real. |
| Salidas por los ViewModels | Se repitieron las nueve salidas con datos y servicios sintéticos, además de un filtro editado sin actualizar y una exportación directa. Se contrastaron texto, criterios e importes con los valores esperados. |
| Rendimiento de la comprobación | En dos ejecuciones `Release` de Linux, los 48 casos del paginador tomaron entre 8 y 10 ms en total y el lote PDF/raster de la prueba entre 1,25 y 1,28 s. Estas mediciones cubren el código enlazado, sin incluir interacción, renderizado de WPF ni impresión física. |

## Estado de los criterios de aceptación

| Área | Evidencia disponible | Comprobación pendiente |
| --- | --- | --- |
| Identidad | ICO igual byte a byte, SVG con las mismas rutas y proporciones, y geometrías WPF iguales a la referencia. Los tokens y recursos generados coinciden. | Revisar escala, alineación y tipografía de interfaz y de Segoe UI incrustada en PDF en Windows. Revisar la iconografía y los estilos heredados que aún se usan. |
| Contraste | Pasaron 11 pares de texto y 4 de elementos visuales. Texto normal de página 18,46:1, franja documental 11,88:1, selección 3,23:1 y foco sobre blanco 3,85:1. | Comprobar estados reales y colores del SO, contraste en modo de alto contraste y el borde de controles sobre superficies alternas. El borde de control sobre blanco mide 3,05:1 y requiere revisar el fondo adyacente en ejecución. |
| Espacio y rendimiento | Se cotejaron márgenes compartidos y regiones acotadas. Antigüedad habilita el desplazamiento interno con reciclaje de filas. | Medir operaciones y transiciones WPF en equipos de referencia. Verificar que los controles siguen visibles, sin recortes, y comprobar la matriz de DPI. |
| Teclado, foco y lector de pantalla | Nombres accesibles en filtros, rutas y acciones compactas. Los botones de cancelación y confirmación conservan su configuración y el foco seguro declarado. | Probar recorrido de teclado, foco inicial y retorno, lector de pantalla, superposición de avisos y atajos de Caja. |
| Integridad funcional | Los contratos de los controles tocados conservan bindings, comandos y columnas. La lógica de negocio sigue en los servicios de la línea base. Las pruebas sintéticas conservaron criterio y salida completa. | Comparar operaciones por rol, períodos cerrados, totales contables, confirmación, cancelación, rechazo, reintento y doble clic contra la línea base en una base aislada. |
| Documentos | Carta, franja, logo, repetición, pie, totales, escala de grises y rasterización a 300 DPI verificados en Linux. Excel queda fuera de la matriz porque no existe un exportador en la línea base. | Verificar diálogo, color, orientación, rango de páginas, área imprimible y recortes con un controlador real. |

La paginación tradicional sigue activa en Clientes. Los otros listados conservan el desplazamiento documentado en la [fase 6](RocaMaya_Migracion_Fase6.md). Los fondos y bordes están centralizados en las vistas migradas, con algunas claves y diccionarios heredados para compatibilidad. La verificación final debe distinguir los estilos efectivamente usados del código de compatibilidad disponible.

## Validación en Windows

Usar un checkout y una base de pruebas aislados. Comparar contra `04a0c69`, la línea base del inicio de la migración, y registrar los casos por pantalla con datos iguales. Ejecutar al menos:

- 1024×768 al 100 %, 1280×720 al 100/125 %, 1366×768 y 1920×1080 al 100/125/150 %, 2560×1440 al 100/150 % y 3840×2160 al 150/200 %. Probar 1024×640 DIP y un ancho que contraiga automáticamente el menú.
- Gerencia y Empleado. Abrir Caja, hacer venta de contado y a crédito, probar abonos, cancelar y cerrar. Comprobar existencias, importes altos y cero, cierres y períodos contables.
- Clientes, Proveedores, Kardex, Compras, Antigüedad y Contabilidad. Comparar filtros aplicados frente a pendientes, navegación por teclado, filas, orden, totales, textos largos, vacío y errores.
- PDF e impresión de una y varias páginas, Carta en las dos orientaciones, rango parcial, modalidad económica, impresora física y PDF del sistema. Cotejar las salidas con una consulta de referencia y adjuntar la evidencia a la lista de calidad.
