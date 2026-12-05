# Roca Maya — Guía de marca v0.9.0

# 01. Identidad y dirección visual
**Aprobado.** Profesional híbrido, navegación oscura y superficie de trabajo clara. Densidad adaptativa: compacta en tablas, inventario y filtros; equilibrada en formularios, diálogos, indicadores y gráficos; inicio de sesión con aire suficiente. Atributos: profesional, organizada, eficiente, clara, confiable y moderna. Contenedores funcionales, no tarjetas para cada elemento.

Reglas transversales: optimizar espacio; preservar legibilidad; evitar decoración, márgenes excesivos y contenedores repetidos; conservar filtros, logotipo, exportaciones, impresión, campos, permisos y validaciones; reducir pasos; centralizar recursos. El contenido principal debe aprovechar el espacio sobrante. No introducir funcionalidades ni cambiar reglas del negocio por motivos visuales.

**Registro de aprobación:** 1.1 D, 1.2 D, 1.3 A, 1.4 B.


# 02. Paleta institucional
Mantener los ocho colores originales. La identidad no se sustituye por otra marca. Composición aproximada 80% neutros, 17% estructura, 3% acentos; no es una cuota rígida de píxeles. Crema exclusiva de marca, no fondo funcional. Contraste normal objetivo 4.5:1.

| Token | HEX | Responsabilidad |
| --- | --- | --- |
| Primary | #58B8E8 | Marca, acentos y selección; no texto sobre blanco |
| Bright | #68C8E8 | Acento brillante sobre oscuro |
| Secondary | #3888C0 | Interacciones y enfoque; verificar contraste |
| Navigation | #193A52 | Navegación y acciones principales |
| InstitutionalNavy | #1E3A5F | Identidad documental institucional |
| BlackPrimary | #080818 | Texto principal y valores |
| BlackPure | #080808 | Compatibilidad gráfica; no uso indiscriminado |
| Cream | #EFE5D0 | Uso exclusivo de identidad de marca |
Combinaciones: azul de marca sobre oscuro, variante oscura sobre blanco o crema, monocromática cuando proceda. No usar azul claro de marca como texto funcional sobre blanco. El logo y la geometría original permanecen intactos.

**Registro de aprobación:** 2.1 A, 2.2 C, 2.3 C, 2.4 A, 2.5 D, 2.6 A, 2.7 A.


# 03. Paleta funcional
Neutro azulado suave. Jerarquía de texto, estados y bordes separados de la identidad.

| Superficie | HEX |
| --- | --- |
| Page | #F4F7FA |
| Default | #FFFFFF |
| Secondary | #EAF0F5 |
| Border | #D4DEE6 |

| Texto | HEX |
| --- | --- |
| Primary | #080818 |
| Heading | #193A52 |
| Secondary | #44596B |
| Muted | #526A7A |
| Placeholder | #607585 |
| Disabled | #8999A6 |
| Inverse | #FFFFFF |

| Estado | Base | Suave | Texto | Borde |
| --- | --- | --- | --- | --- |
| Success | #27845D | #E5F3EB | #17603E | #A8D3BA |
| Error | #C24141 | #FCEBEC | #962D30 | #E8B5B7 |
| Warning | #AD761C | #FFF3D6 | #805500 | #E8D099 |
| Info | #256C9E | #E5F1FA | #19557E | #ACCCE5 |
| Neutral | #637789 | #EDF1F5 | #44596B | #D0DCE5 |

| Borde | HEX |
| --- | --- |
| Subtle | #E2E9EF |
| Standard | #D4DEE6 |
| Control | #8496A5 |
| Focus | #3888C0 |

| Acción/estado | Valores |
| --- | --- |
| Primary | Normal: #193A52, Hover: #254B66, Pressed: #102B3E, Foreground: #FFFFFF |
| Secondary | Normal: #FFFFFF, Hover: #EAF0F5, Pressed: #DCE6EE, Border: #D4DEE6, PressedBorder: #C2D1DD, Selected: #DCEEF8, SelectedBorder: #3888C0 |
| Disabled | Background: #E7EDF2, Foreground: #8999A6, Border: #D4DEE6 |
| SecondaryDisabled | Background: #F0F3F6, Border: #D4DEE6 |
| Danger | Normal: #962D30, Hover: #AD383B, Pressed: #762326, Foreground: #FFFFFF |
Selección: #DCEEF8 con indicador lateral #3888C0 de 3 DIP. Intensidad semántica adaptativa: baja texto/icono; media fondo pastel y texto oscuro; alta borde y énfasis; crítica diálogo o aviso prominente. Estados provisionales: pagado/activo verde; pendiente/inactivo/anulado neutro; parcial azul; vencido/sin stock rojo; próximo a vencer/stock bajo ámbar. Confirmar estados reales. No depender solo del color ni teñir filas enteras. Deshabilitado se reserva a controles inactivos, no a información necesaria. Los tokens de borde de control prevalecen donde se requiera un límite perceptible. Verificar contrastes de controles y foco.

**Registro de aprobación:** 3.1 C, 3.2 A, 3.3 A, 3.4 A, 3.5 D, 3.6 D, 3.7 B, 3.8 A, 3.9 A, 3.10 A.


# 04. Paleta de gráficos
Doce familias pastel, cada una con tres intensidades. Soft para áreas, Base para barras y segmentos, Strong para líneas, puntos y contornos cuando corresponda.

| Familia | Soft | Base | Strong |
| --- | --- | --- | --- |
| Sky | #E1F1FA | #A8D4EC | #367AA3 |
| Steel | #E6EDF7 | #B4C5E0 | #536D9B |
| Mint | #E6F4ED | #B8E0CE | #337C60 |
| Sage | #EDF3E4 | #C6D9AC | #617A38 |
| Peach | #FBEDE5 | #F1C4AE | #AD633D |
| Coral | #F9E6E6 | #EDB6B6 | #AD494D |
| Lavender | #F1EBF8 | #D8C9ED | #7755A3 |
| Rose | #F7E9F1 | #E8C3D9 | #99577F |
| Vanilla | #FAF4DF | #F1E0AA | #92701D |
| Sand | #F1EBE2 | #DDCEB8 | #80674B |
| Turquoise | #E3F3F2 | #AADBD9 | #327F7C |
| Slate | #EDF1F5 | #CBD5E1 | #52647B |

| Concepto | Familia |
| --- | --- |
| Revenue | Sky |
| Expense | Peach |
| Cost | Sand |
| Profit | Mint |
| Loss | Coral |
| Assets | Steel |
| Liabilities | Lavender |
| Equity | Sage |
| CashIn | Turquoise |
| CashOut | Peach |
| Other | Slate |
Orden categórico estable: Sky, Peach, Lavender, Mint, Vanilla, Rose, Steel, Sage, Coral, Turquoise, Sand, Slate. Mantener identidad de categorías al filtrar y reordenar; Otros siempre Slate. Comparación de períodos dentro de la misma familia, distinta intensidad; Base/Strong como mapeo de referencia a verificar, nunca neutralizar arbitrariamente el período anterior. Distinguir familias repetidas mediante etiquetas, contornos o patrones. Preferir 2–6 series simultáneas, no aplicar color aleatorio. En gráficos de una serie usar una sola familia salvo significado explícito.

| Escala secuencial | Valores |
| --- | --- |
| Sky | #E1F1FA · #C5E3F4 · #A8D4EC · #70ACD0 · #367AA3 |
| Mint | #E6F4ED · #CDEADC · #B8E0CE · #78B99C · #337C60 |
| Lavender | #F1EBF8 · #E5DBF3 · #D8C9ED · #AD95D2 · #7755A3 |

Escala divergente: #AD494D · #D88F93 · #F9E6E6 · #EDF1F5 · #E6F4ED · #8DC9AD · #337C60. Interpretación desfavorable/neutra/favorable según significado, no signo matemático.

| Elemento | HEX |
| --- | --- |
| Surface | #FFFFFF |
| Title | #193A52 |
| Value | #080818 |
| Label | #44596B |
| Caption | #526A7A |
| GridLine | #E2E9EF |
| Axis | #8496A5 |
| ReferenceLine | #526A7A |
| TooltipBackground | #193A52 |
| TooltipForeground | #FFFFFF |
Mismo sistema de color WPF y PDF; contraste adaptativo, texto normal 4.5:1 y componentes gráficos esenciales 3:1 o señales alternativas suficientes. Áreas suaves, bordes adaptados a tamaño/geometría, líneas intensas, anillos con segmentos diferenciados. Probar escala de grises y percepción cromática. Sin gradientes decorativos.

**Registro de aprobación:** 4.1 B, 4.2 C, 4.3 B, 4.4 B, 4.5 B, 4.6 A, 4.7 D, 4.8 A, 4.9 C, 4.10 A, 4.11 A, 4.12 A.


# 05. Tipografía
Segoe UI como familia única en interfaz. Pesos 400 regular, 500 medio, 600 semibold, 700 bold; verificar peso disponible y alternativa más cercana. Escala compacta definitiva e interlineado armonizado en 15.2.

| Token | Tamaño DIP | Línea DIP |
| --- | --- | --- |
| Display | 28 | 34 |
| H1 | 22 | 27 |
| H2 | 18 | 22 |
| H3 | 16 | 20 |
| H4 | 14 | 18 |
| Body | 13 | 16 |
| BodySmall | 12 | 15 |
| Caption | 11 | 14 |
| Micro | 10 | 13 |
Asignación genérica armonizada por equivalencia de token; especificaciones posteriores de componentes prevalecen.

| Componente | DIP | Peso |
| --- | --- | --- |
| Login/título pantalla/reporte WPF | 22 | 700 |
| Modal | 16 | 600 |
| Sección | 18 | 600 |
| Subsección | 16 | 600 |
| Grupo | 14 | 600 |
| Tarjeta/título | 13 | 600 |
| KPI etiqueta | 12 | 500 |
| KPI valor | 22 | 700 |
| Total principal de cobro | 28 | 700 |
| Subtotal | 14 | 600 |
| Navegación | 13 | 500 |
| Grupo navegación | 10 | 600 |
| Pestaña | 12 | 500 |
| Botón normal | 13 | 600 |
| Botón compacto | 12 | 600 |
| Etiqueta campo | 12 | 500 |
| Campo/placeholder | 13 | 400 |
| Filtro compacto | 12 | 400 |
| Tabla encabezado compacto | 12 | 600 |
| Tabla celda compacta | 12 | 400 |
| Tabla celda normal | 13 | 400 |
| Tabla total | 13 | 600 |
| Estado tabla | 11 | 500 |
| Gráfico título estándar | 14 | 600 |
| Gráfico leyenda/eje | 11 | 400 |
| Gráfico valor | 11 | 500 |
| Tooltip | 11 | 400 |
| Notificación | 13 | 400 |
| Validación | 11 | 500 |
| Ayuda | 11 | 400 |
| Metadatos | 10 | 400 |
La densidad se logra principalmente mediante tamaños de controles y separación; no reducir texto para encajar. Micro exclusivamente información auxiliar. Capitalización natural, mayúsculas en acrónimos/códigos y agrupaciones pequeñas justificadas. Cifras tabulares si la fuente y renderizador lo soportan (`Typography.NumeralAlignment="Tabular"`). Formatos: L 12,450.00; -L 1,250.00; L 0.00; 1,250; 12.50 según unidad; 15.25%; +12.50%; -8.25%; 05/12/2026; 08:30 a. m.; — si no disponible. El signo negativo basta; no color obligatorio ni paréntesis por defecto. Alinear nombres, códigos, fechas, estados y descripciones a izquierda; valores y encabezados numéricos a derecha; iconos y texto de botón al centro. Nombres largos pueden usar elipsis con acceso completo; mensajes y descripciones con ajuste de línea; importes e identificadores esenciales no se pierden. PDF usa escala pt independiente (14). Verificar fuentes, métricas y permisos de incrustación; alternativa documental Noto Sans.

**Registro de aprobación:** 5.1 A, 5.2 A, 5.3 A, 5.4 B, 5.5 A, 5.6 A, 5.7 C, 5.8 B, 5.9 A, 5.10 C, 5.11 A, 5.12 D, 5.13 A, 5.14 A, 5.15 A.


# 07. Iconografía, logotipos y geometría
Iconografía lineal media, referencia Lucide, trazo de referencia 1.75 en viewBox 24, extremos y uniones redondeados. Una sola familia vectorial, verificar licencia y disponibilidad en repositorio. No emoji, no mezcla de familias, no icono ambiguo; tooltip y nombre accesible en iconos de acción.

| Tamaño DIP | Uso |
| --- | --- |
| 12 | ordenamiento, desplegable, acción XS |
| 16 | tabla, filtros, búsqueda, estados, botón SM |
| 20 | navegación, botón MD, notificación, sección |
| 24 | acción destacada, KPI |
| 32 | confirmación |
| 48 | estado vacío |
Catálogo: plus Agregar; pencil Editar; trash-2 Eliminar; x Cancelar/Cerrar según contexto; check Confirmar; save Guardar; search Buscar; filter Filtrar; refresh-cw Actualizar; download Exportar; printer Imprimir; eye Consultar; layout-dashboard Resumen; shopping-cart Ventas; shopping-bag Compras; package Inventario; users Clientes; truck Proveedores; calculator Contabilidad; wallet Caja; chart-column Reportes; settings Configuración; log-out Cerrar sesión; menu Menú; check-circle Éxito; circle-x Error; alert-triangle Advertencia; info Información; clock Pendiente; lock Bloqueado; calendar Fecha; chevron-down Desplegar; chevron-left/right anterior/siguiente; arrow-up-down Ordenar; more-horizontal Más acciones. Anular debe distinguirse de eliminar (ban como ejemplo, confirmar contexto). Monocromáticos por defecto: #193A52 principal, #526A7A auxiliar, #3888C0 interactivo, #8999A6 deshabilitado, colores semánticos oscuros según estado; sobre oscuro blanco y selección #58B8E8.

**Marca original obligatoria:** conservar SVG, DrawingImage WPF, icono ICO y proporciones. Las variantes complementarias son recolores del original exclusivamente; no redibujar, no cambiar tipografía o perspectiva. `Stretch="Uniform"`; verificar recurso WPF por separado. En encabezados, lateral derecho cuando obligatorio; login conserva su identidad y distribución específica hasta revisar su ficha.

| Caja WPF | Ancho × alto DIP |
| --- | --- |
| XL | 192 × 80 |
| LG | 144 × 60 |
| MD | 120 × 50 |
| SM | 96 × 40 |
| XS | 72 × 30 |
Tamaños ICO de uso: 16, 24, 48, 64, 256; verificar resoluciones existentes, no inventar nuevos archivos.

| Geometría | DIP |
| --- | --- |
| Celdas | 0 |
| Indicadores pequeños | 2 |
| Botones, entradas, estado, pestaña, tabla, tooltip | 4 |
| Tarjetas, gráficos, notificación | 6 |
| Modal | 8 |
| Borde y divisor | 1 |
| Enfoque | 2 |
| Selección | 3 |
| Semántico | 4 |
Sin cambios de tamaño por focus/selección. Elevación funcional: nivel 0 sin sombra; nivel 1 flotantes 10%, blur 8 DIP, desplazamiento 2; nivel 2 modales 16%, blur 16, desplazamiento 4. No sombras en tablas, botones, campos, KPI, gráficos ni navegación. Ventanas nativas pueden mantener sombra OS. Probar rendimiento y nitidez DPI.

**Registro de aprobación:** 7.1 B, 7.2 A, 7.3 A, 7.4 A, 7.5 C, 7.6 A, 7.7 B, 7.8 B, 7.9 A, 7.10 D, 7.11 A.
