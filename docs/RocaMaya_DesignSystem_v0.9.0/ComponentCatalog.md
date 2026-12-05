# Roca Maya — Catálogo de componentes v0.9.0

# 06. Espaciado y distribución
Base 4 DIP; 2 solo para microajustes ópticos. Márgenes exteriores y padding general 8 DIP. Valores específicos de componentes prevalecen.

| Token | DIP |
| --- | --- |
| None | 0 |
| Micro | 2 |
| XS | 4 |
| SM | 8 |
| MD | 12 |
| LG | 16 |
| XL | 20 |
| 2XL | 24 |
| 3XL | 32 |
| 4XL | 40 |
| 5XL | 48 |
| 6XL | 64 |

| Relación | DIP |
| --- | --- |
| IconText | 8 |
| LabelField | 4 |
| FieldHelp | 4 |
| FieldError | 4 |
| RelatedButtons | 8 |
| ConsecutiveFilters | 8 |
| FieldsSameRow | 12 |
| FormRows | 12 |
| TitleDescription | 4 |
| TitleContent | 12 |
| Cards | 12 |
| Subsections | 16 |
| Sections | 24 |
Cuadrícula conceptual de 12 columnas (12, 6/6, 4/4/4, 3/3/3/3, 8/4, 9/3, 3/5/4), no obligación de crear doce ColumnDefinitions. Campos cortos ajustados a contenido, nombres y descripciones flexibles. Densidad según pantalla, no selector global obligatorio. Alineaciones compartidas entre título, filtros, contenido y totales. El área útil crece; no agrandar separaciones, iconos o botones por llenar espacio. Prioridad vertical: encabezado mínimo, indicadores si aportan, filtros y acciones visibles, contenido principal expansivo, totales y paginación pertinentes.

Restricciones ESP-01 a ESP-15: utilizar recursos aprobados; evitar margen duplicado; evitar tarjetas anidadas; no inflar controles; mantener etiqueta/campo/error próximos; no filas vacías de relleno; expandir tablas; evitar scroll horizontal innecesario; mantener acciones importantes visibles; auto/proporcional; no espacios en texto para alinear; no encoger tipografía; evitar scroll anidado; preservar filtros y acciones; no decorar por espacio sobrante. La tabla de densidades inicial de 06.9 no sustituye la decisión de margen/padding general de 8 DIP: valores de tabla/indicador/modal especificados después son excepciones.

**Registro de aprobación:** 6.1 A, 6.2 A, 6.3 A, 6.4 B, 6.5 E, 6.6 C, 6.7 C, 6.8 C, 6.9 B, 6.10 B, 6.11 C, 6.12 A, 6.13 A, 6.14 A.


# 08. Botones y componentes interactivos
Seis variantes: primario (#193A52 fondo, blanco texto), secundario (blanco, borde de control), terciario (#EAF0F5), fantasma (transparente), destructivo (#962D30 con blanco), destructivo secundario (blanco con texto/borde #962D30). Una acción principal por región funcional. Confirmación destructiva utiliza texto explícito.

**Solo texto** en botones convencionales. Acciones de tabla, paginación y cierre pueden ser solo icono según las excepciones aprobadas. No combinar texto e icono decorativo. Indicadores funcionales de entradas y carga no son ornamento; preferir texto de estado en botón.

| Tamaño | Altura mín. | Fuente | Icono | Padding H | Ancho mín. texto |
| --- | --- | --- | --- | --- | --- |
| XS | 24 | 11 | 12 | 8 | 48 |
| SM | 28 | 12 | 16 | 8 | 56 |
| MD | 32 | 13 | 20 | 8 | 72 |
| LG | 40 | 14 | 24 | 12 | 96 |
Peso 600, radio 4 y borde 1. Ancho automático con mínimo; icono cuadrado; botón general MD, filtros/barras SM, tabla/paginación XS, login/cobro LG. Botones de formulario a derecha, principal al extremo derecho, separación 8. Tabla: 1–3 iconos visibles; 4+ acciones principales y menú complementario. No ocultar funciones obligatorias. Exportación agrupada mediante botón de texto Exportar; excepción si requisito exige acciones independientes. Estados normal, hover, pressed, focus (2 DIP sin reflow), deshabilitado, procesando y completado. Usar colores del JSON, bloquear duplicados hasta conocer resultado, no falsear éxito.

| Control | Dimensión |
| --- | --- |
| Checkbox | 16 × 16 DIP |
| Radio | 16 × 16 DIP |
| Switch | 34 × 18 DIP |
| Segmentado | 28 DIP mínimo |
| Etiqueta | 12 DIP, separación 8 |
Checkbox/radio incluyen etiqueta en área interactiva. Switch solo para configuración binaria de efecto inmediato. Transición hover 100 ms, selección 80 ms, switch 120 ms; pressed/focus/error/carga/deshabilitación inmediatos. Sin rebotes ni escalado; respetar movimiento reducido.

**Registro de aprobación:** 8.1 A, 8.2 A, 8.3 A, 8.4 C, 8.5 A, 8.6 C, 8.7 D, 8.8 B, 8.9 A, 8.10 A, 8.11 A, 8.12 A.


# 09. Entradas y formularios
Catálogo: texto, número, moneda, porcentaje, contraseña, fecha, selector, búsqueda, identificador, multilínea. Etiquetas superiores en formularios y laterales en filtros/configuración compacta. Asterisco para obligatorios y nota explicativa cuando proceda.

| Tamaño | Altura mín. | Fuente | Icono | Padding H |
| --- | --- | --- | --- | --- |
| XS | 24 | 11 | 12 | 8 |
| SM | 28 | 12 | 16 | 8 |
| MD | 32 | 13 | 16 | 8 |
| LG | 40 | 14 | 20 | 8 |
Radio 4, borde 1, multilínea mínimo 64 DIP. XS edición en tabla; SM filtros/buscadores; MD formularios/caja; LG login/entrada principal de cobro. Estados: normal blanco borde #8496A5; hover borde #526A7A; focus #3888C0 2 DIP; error #962D30 y mensaje; advertencia #AD761C y mensaje; solo lectura #EAF0F5 con valor legible/copiar; deshabilitado #E7EDF2. No modificar geometría al cambiar estado ni teñir de verde cada campo válido.

Moneda con prefijo fijo, derecha, formateo al finalizar edición; cantidad con precisión por unidad; porcentaje con límites de negocio; identificadores como texto y ceros iniciales; fecha DD/MM/AAAA con escritura y calendario; contraseña oculta por defecto; longitud según modelo. Distinguir vacío de cero; no corregir silenciosamente. Selector convencional para listas cortas, búsqueda para listas extensas, modal para información adicional. Formularios proporcionales según contenido y reflujo. Validar caracteres básicos durante escritura, formato/rango al salir, reglas completas al guardar. Mensaje junto al campo, resumen compacto si hay varios; lenguaje comprensible; no mostrar excepciones técnicas.

Filtros obligatorios/frecuentes visibles, complementarios desplegables; exportar criterios aplicados y no cambios pendientes. Preservar todos los controles y permisos del módulo (ver ScreenRequirements.md). Teclado: Tab/Shift+Tab en orden visual, Enter selección o acción segura, Esc cierra lista/cancela con advertencia de cambios, Ctrl+A/C/V, flechas en listas, Space para selección. Enter no confirma operaciones irreversibles accidentalmente ni sustituye salto de línea en multilínea.

**Registro de aprobación:** 9.1 A, 9.2 A, 9.3 D, 9.4 A, 9.5 A, 9.6 A, 9.7 D, 9.8 D, 9.9 D, 9.10 D, 9.11 A, 9.12 A, 9.13 A, 9.14 A.


# 10. Tablas y registros
**Estilo definitivo:** encabezado institucional oscuro #193A52, texto blanco, peso 600; filas alternadas #FFFFFF/#F4F7FA. Selección #DCEEF8 y lateral #3888C0 3 DIP. Encabezado fijo al desplazar. No imponer cuadrícula completa.

| Densidad | Fila | Encabezado | Fuente datos | Fuente encabezado | Padding H | Padding V | Icono | Botón |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Compact | 28 | 28 | 12 | 12 | 8 | 4 | 12 | 24 |
| Normal | 32 | 32 | 13 | 13 | 8 | 4 | 16 | 28 |
| Comfortable | 40 | 36 | 13 | 13 | 12 | 8 | 20 | 32 |
Compacta por defecto en catálogos/consultas/libros/selectores; normal para edición, cómoda para multilínea. Divisor 1 DIP si se requiere. Alturas mínimas, no recorte.

| Columna | Mínimo | Preferido DIP |
| --- | --- | --- |
| Check | 36 | 36 |
| RowNumber | 40 | 48 |
| Code | 72 | 96 |
| Identifier | 112 | 140 |
| Date | 96 | 112 |
| DateTime | 144 | 160 |
| Name | 120 | flex |
| Description | 160 | flex |
| Category | 100 | flex |
| Quantity | 64 | 88 |
| UnitPrice | 96 | 112 |
| Amount | 112 | 144 |
| Percent | 64 | 80 |
| Status | 96 | 120 |
Columna de acciones 40/72/104 DIP para 1/2/3 controles visibles, ampliar si hace falta. Nombres y descripciones flexibles; montos completos sin truncar; encabezados numéricos a derecha. Hover suave, foco visible, selección sin reflow; selección múltiple con checkbox y conteo cuando proceda. Ordenamiento tipado (fechas/números), restringir en documentos de orden obligatorio; filtros en barra externa.

Paginación tradicional para consultas: 50 por defecto, opciones 25/50/100/250; primera/anterior/siguiente/última, rango y total. Detalles de una operación pueden seguir su desplazamiento funcional; no introducir paginación que oculte líneas necesarias. Total de página, selección y total filtrado inequívocos; pie fijo cuando pertinente. Grupos #EAF0F5 peso 600, subtotales #F4F7FA peso 600, total general #EAF0F5 peso 700, total principal excepcional oscuro. Edición directa para cantidades/costos/campos simples cuando autorizada, modal para edición compleja; consultas no editables por defecto.

Estados comerciales: etiquetas 20 DIP mínimo, 11 DIP peso 500, padding H 8, radio 4, fondo pastel y texto oscuro. Personalización solo consultas extensas: anchos y visibilidad opcional; no ocultar datos obligatorios ni alterar estructura contable formal. Estados sin registros/sin resultados/carga/error diferenciados, conservar encabezados. Virtualización cuando compatible, consultas por bloque, evitar scroll anidado, ordenamiento y totales sobre alcance correcto, exportación independiente de filas renderizadas. Preservar selección por identificador cuando proceda.

**Registro de aprobación:** 10.1 C, 10.2 A, 10.3 A, 10.4 C, 10.5 A, 10.6 A, 10.7 A, 10.8 B, 10.9 A, 10.10 B, 10.11 D, 10.12 A, 10.13 A, 10.14 A.


# 11. Tarjetas, indicadores y gráficos
Indicadores en contenedor compartido, separado por divisores sutiles; no una tarjeta por KPI. Etiqueta, valor, variación y tendencia histórica cuando exista una comparación válida. No inventar tendencias; mostrar — si no hay comparación válida o denominador cero. Interpretar cambio favorable/desfavorable según objetivo, no signo; neutral si no hay criterio.

| KPI | Alto mín. | Ancho ref. | Etiqueta | Valor | Auxiliar | Padding |
| --- | --- | --- | --- | --- | --- | --- |
| SM | 64 | 160 | 11 | 18 | 10 | 8 |
| MD | 88 | 200 | 12 | 22 | 11 | 8 |
| LG | 112 | 240 | 13 | 28 | 12 | 12 |
Valores peso 700, radio contenedor 6. SM operativa, MD financiera, LG destacado. Sin recorte monetario.

Gráficos permitidos: barras verticales y horizontales, líneas, áreas, anillos, barras apiladas, barras divergentes, cascada. Sin 3D, radares o velocímetros decorativos. Leyenda **superior**, omitir solo si redundante.

| Gráfico | Ancho | Alto | Padding | Título | Etiqueta | Leyenda |
| --- | --- | --- | --- | --- | --- | --- |
| XS | 120 | 48 | 4 | — | — | — |
| SM | 240 | 160 | 8 | 13 | 11 | 11 |
| MD | 320 | 240 | 8 | 14 | 11 | 11 |
| LG | 480 | 320 | 12 | 16 | 12 | 12 |
Dimensiones en DIP, referenciales. Títulos 600; ejes/cuadrícula 1 DIP, línea de referencia 1–2, datos 2, puntos 5, contorno barras 1 si necesario, esquinas 0–2, separación grupos ~25%. Barras base cero; líneas rango ajustado explícito; evitar etiquetas diagonales y mostrar unidad/valor completo mediante tooltip o tabla. Anillo 112/160/224 DIP, radio interior 60%, 1–2 DIP separación, preferir 2–6 categorías, Otros pizarra; centro total o porcentaje, solo partes de un total válido. Hover tooltip, selección destaca, teclado accesible; leyenda puede alternar series cuando proceda; doble clic sin acción por defecto; abrir detalle solo si existe. Tabla principal en inventarios/historiales, indicadores y gráficos en panel gerencial, analítica donde sea pertinente. No introducir gráficos en módulos que no los requieren.

**Registro de aprobación:** 11.1 B, 11.2 A, 11.3 D, 11.4 A, 11.5 A, 11.6 A, 11.7 A, 11.8 A, 11.9 B, 11.10 A, 11.11 D, 11.12 A, 11.13 A.


# 12. Navegación y estructura de pantallas
Menú lateral **contraíble**, no imponer nuevos submenús. Ancho 184 expandido, 160 intermedio, 48 contraído; elemento 32 DIP mínimo, icono 20, fuente 13, padding 8/4, gap 8, sangría 16 si aplica, indicador 3. Agrupaciones según módulos reales, una pantalla activa, respetar roles. Tooltips en contraído. No duplicar marca en menú y encabezado innecesariamente.

Encabezado compacto: título 22/700, subtítulo opcional 12, logo original a derecha hasta 96×40 cuando obligatorio, acciones 28/32, margen/gap 8. Seis regiones: navegación, encabezado, indicadores opcionales, filtros/acciones, contenido expansivo, totales/paginación. Seis patrones: catálogo, operación, consulta/reporte, panel gerencial, mantenimiento, selector. Pantallas relacionadas mediante modales; no panel lateral nuevo; operación/reporte principal conserva espacio completo.

| Ancho disponible DIP | Comportamiento |
| --- | --- |
| <1000 | 48 contraído |
| 1000–1199 | 160 intermedio |
| 1200–1599 | 184 expandido |
| ≥1600 | 184 y contenido ampliado |
Objetivo inicial ventana 1024×640 DIP; comprobar DPI real, no equivale a píxeles físicos. Reflujo de campos/filtros, desplazamiento cuando no quepa, sin encoger tipografía. El usuario puede contraer navegación; no ocultar acciones críticas. Al cambiar vista conservar shell, indicar activa, confirmar cambios pendientes, recuperar filtros cuando proceda, mantener selección válida, limpiar estado de sesión al cerrar. Sin animaciones extensas. Ficha de requisitos antes de tocar cada vista (ScreenRequirements.md).

**Registro de aprobación:** 12.1 B, 12.2 B, 12.3 A, 12.4 C, 12.5 A, 12.6 A, 12.7 A, 12.8 A, 12.9 B, 12.10 A, 12.11 A.


# 13. Modales, notificaciones y estados
Ventanas personalizadas institucionales, preservando comportamiento de Windows. Encabezado fijo (título 16/600, cierre), contenido adaptable y pie fijo con botones de texto a derecha. Logo original lateral cuando obligatorio. Radio 8, borde 1, padding 8, gaps 8–12, sombra nivel 2, overlay #080818 30% cuando aplique.

| Modal | Ancho × alto referencia DIP | Uso |
| --- | --- | --- |
| XS | 320 × 192 | Confirmación/aviso |
| SM | 400 × 280 | Formulario pequeño |
| MD | 560 × 400 | Creación/edición |
| LG | 800 × 560 | Selector/consulta |
| XL | 1024 × 680 | Formulario complejo |
Ajustar al área de trabajo real, no inflar contenido. Confirmar acciones destructivas, anulación, cierre de períodos, cambios sin guardar y masivas irreversibles; no confirmar consultas, filtros o guardados simples salvo requisito. Mensaje específico y botones explícitos; no foco predeterminado peligroso. Enfoque atrapado en modal, restaurar al cerrar; evitar anidación salvo necesidad.

Cuatro mecanismos: toast (resultado breve), banner (condición persistente de módulo), inline (validación), diálogo bloqueante (crítico). Toast superior derecha: superficie blanca, franja semántica 4 DIP, icono y título semántico, ancho 280–360, alto mínimo 56, radio 6, padding/gap/margen 8, máximo 3; éxito 3 s, info 5 s, advertencia 8 s o manual, error manual, crítico persistente/diálogo. Pausar temporizador en interacción; no cubrir acciones de forma permanente.

Carga dentro de botón o texto de estado, localizada en región, bloqueante solo si necesario, progreso determinado solo con medición real. No permitir reintento duplicado si resultado incierto: verificar estado real. Estados vacíos/error/acceso restringido: icono 48, título 14/600, descripción 12, gap 8, acción 28/32 según permisos. No confundir error con cero resultados. Movimiento: apertura/cierre modal 120/80 ms, toast 120/100, cambio estado 80, carga/error inmediato; respetar movimiento reducido. Diagnóstico técnico en registros, mensaje útil al usuario.

**Registro de aprobación:** 13.1 B, 13.2 A, 13.3 A, 13.4 A, 13.5 A, 13.6 A, 13.7 A, 13.8 A, 13.9 A, 13.10 A, 13.11 A, 13.12 A.
