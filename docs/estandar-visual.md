# Estándar visual de Roca Maya

La interfaz usa la identidad existente y la estructura de los reportes. Los recursos reutilizables están en `Assets/ColorPalette.xaml`, `Assets/AppPresentation.xaml` y `Assets/ReportPresentation.xaml`. `Assets/BrandPalette.cs` permite consultar la misma paleta desde los gráficos y documentos en C#.

## Colores y tipografía

| Uso | Color |
| --- | --- |
| Marca y acentos | #58B8E8, #68C8E8 y #3888C0 |
| Acciones, enlaces, selección de navegación y líneas de gráficos | #246C9B |
| Acción principal: hover / pulsado | #1D5B83 / #193A52 |
| Fondo general | #F3F8FB |
| Encabezados y secciones | #EAF5FB |
| Tablas y campos | #FFFFFF |
| Texto principal | #080818 |
| Texto secundario | #526A7A |
| Bordes | #C8DCE8 |
| Acción destructiva / error | #B42318 sobre #FEE4E2 |
| Estado favorable | #287553 sobre #E5F2E9 |
| Advertencia / referencia | #9A5B23 sobre #FFF0CC |
| Información | #245D86 sobre #EAF5FB |
| Neutral | #526A7A sobre #EDF2F5 |
| Navegación lateral | #193A52 |
| Navegación: hover / pulsado | #27485F / #224761 |
| Texto de navegación / auxiliar | #E7EFF3 / #B7CBD8 |
| Selección de filas | #D6ECF7 |
| Divisiones | #D8E5ED |
| Acceso: superficie crema / sombra | #EFE5D0 / #080808 |
| Superposición de carga | #BFF3F8FB (formato WPF #AARRGGBB) |

Todos los valores se definen en `ColorPalette.xaml`. En XAML se usan recursos `RocaMaya…Brush`; no escribir colores locales ni siquiera para blanco. `Transparent` se conserva para composición. En C# usar `BrandPalette.Hex("Action")` o `BrandPalette.Brush("White")`.

Los pares de estado se llaman `Success`/`SuccessSoft`, `Warning`/`WarningSoft`, `Danger`/`DangerSoft`, `Info`/`InfoSoft` y `Neutral`/`NeutralSoft`, con prefijo `RocaMaya` y sufijo `Brush`. El color complementa las etiquetas existentes sin introducir reglas nuevas de estado.

### Gráficos

| Recurso con prefijo RocaMaya | Color | Uso |
| --- | --- | --- |
| ChartBlue | #93C5FD | Serie azul |
| ChartMint | #86EFAC | Serie menta |
| ChartPeach | #FDBA74 | Serie durazno |
| ChartLavender | #C4B5FD | Serie lavanda |
| ChartCoral | #FCA5A5 | Serie coral |
| ChartCream | #F3DFAB | Serie crema |
| ChartSlate | #CBD5E1 | Serie gris |
| ChartText | #1E293B | Etiquetas y ejes |

Las barras y leyendas usan estos pasteles en el mismo orden; las líneas de indicadores usan `Action`, los umbrales `Warning` y la cuadrícula `Divider`. Los pasteles distinguen series y no expresan estados. Los logos WPF y SVG/PDF toman su color desde la misma paleta.

Segoe UI. Título de pantalla 21 px seminegrita; botones y campos 12 px; encabezados de tabla 11 px. Las cantidades y totales conservan su jerarquía. El color no sustituye la etiqueta de una acción o estado.

## Distribución

- Margen exterior 16 px horizontal y 12 px vertical, sin limitar el ancho del contenido.
- Encabezado común con título a la izquierda y logo de 108 × 44 px a la derecha. Relleno 12 × 8 px; separación inferior 8 px.
- Filtros y búsquedas debajo del encabezado. Exportar PDF e Imprimir al extremo derecho de esa fila, en ese orden.
- Separación entre secciones 8 px y entre columnas 12 px. Los formularios mantienen 4 px entre etiqueta y campo.
- Preferir fondo continuo; usar blanco para tablas, listas y formularios que requieren contraste.
- Las pestañas de proveedores heredan el encabezado de Compras: no duplicar el logo dentro de la pestaña.
- Tablas y listas ocupan el espacio restante con desplazamiento. No centrar verticalmente las pantallas de trabajo.

## Acciones

- `AppPrimaryButton`: crear, registrar, guardar, confirmar y cobrar. Fondo azul y texto blanco.
- `AppButton`: consultar, cancelar, volver, exportar e imprimir. Fondo blanco, texto y borde azules.
- `AppDangerButton`: vaciar, quitar o eliminar. Rojo suave y etiqueta explícita.
- `AppNavigationButton`: hamburguesa y cerrar sesión. Texto claro con hover y pulsación oscuros.
- Altura habitual 34 px y relleno lateral 12 px. Espacio entre botones 8 px. Acciones principales de caja pueden medir 40 px para facilitar el uso repetido.
- Botones de icono 28–32 px con descripción accesible. Los botones que representan filas completas conservan su selección y ancho.
- Estados comunes de hover, pulsación, foco de teclado y deshabilitado. No depender del estilo predeterminado de Windows.
- Acciones secundarias: hover `BlueSurface` y pulsación `BlueSelected`; las destructivas pasan a rojo `Danger` con texto blanco. El foco usa un borde del color del texto para mantener contraste en fondos claros y oscuros.
- Formularios de captura nuevos o actualizados: título arriba, campos debajo y acciones al pie. Omitir el logotipo en los encabezados de captura.

## Aplicación y verificación

Mantener los enlaces, permisos y comandos existentes. Revisar vistas y pestañas a 1366 × 768 y al mínimo de ventana de 1024 × 640; los gráficos y reportes conservan sus unidades y valores. El acceso conserva su composición propia e incorpora la misma marca. Los PDF mantienen su plantilla independiente de impresión.

## Folios en pantalla y en reportes

Usar el folio visible en las columnas y detalles que identifican una operación. Mantener la referencia de factura del proveedor en su propio campo. En los documentos del Diario y del Mayor, mostrar el folio del asiento junto al documento de origen cuando exista. [Formatos y ubicaciones](Convenciones-de-ID.md).
