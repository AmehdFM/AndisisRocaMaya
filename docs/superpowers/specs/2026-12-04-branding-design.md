# Branding de Roca Maya: propuesta e inventario

Fecha: 2026-12-04. Estado: aprobada por el usuario e implementada. El inventario inferior conserva los valores anteriores al cambio.

## Diseño propuesto

Conservar la identidad azul y blanca, corregir el contraste y reutilizar una sola paleta en las pantallas, gráficos y reportes. Se mantiene Segoe UI y la distribución actual.

### Enfoques

- **Conservar y unificar (elegido por el usuario):** completar `Assets/ColorPalette.xaml` y sustituir colores locales por referencias. Aprovecha los recursos existentes y limita los cambios visuales.
- Renovar los azules principales: cambiaría la identidad de todas las pantallas y los logotipos. Descartado por preferencia del usuario.

### Paleta y comportamiento propuestos

| Función | Colores propuestos | Decisión |
| --- | --- | --- |
| Marca | #58B8E8, #68C8E8, #3888C0 y blanco #FFFFFF | Conservar los azules; incorporar blanco como recurso compartido. |
| Acciones y enlaces | #246C9B; hover #1D5B83; pulsado #193A52; texto #FFFFFF | Separar el azul de marca del azul que debe permitir leer texto pequeño. Usar estos colores también en los botones secundarios y enlaces. |
| Navegación | #193A52; hover #27485F; pulsado #224761; selección #246C9B | Plantilla compartida para hamburguesa y cerrar sesión; conservar texto claro en todos los estados y foco visible. |
| Texto | #080818 principal, #526A7A secundario, #E7EFF3 sobre navegación, #B7CBD8 auxiliar | Conservar; reservar blanco para texto invertido. |
| Superficies | #F3F8FB general, #FFFFFF paneles, #EAF5FB secciones, #D6ECF7 selección | Reutilizar en todas las vistas. Conservar crema #EFE5D0 en el acceso. |
| Bordes | #C8DCE8 bordes y #D8E5ED divisiones | Conservar. |
| Éxito | #287553 texto sobre #E5F2E9 | Conservar el par existente. |
| Advertencia | #9A5B23 texto sobre #FFF0CC | Conservar el par existente. |
| Error / acción destructiva | #B42318 texto sobre #FEE4E2 | Conservar; el hover de estas acciones debe seguir usando tonos rojos. |
| Información | #245D86 texto sobre #EAF5FB | Añadir como par semántico reutilizable. |
| Neutral | #526A7A texto sobre #EDF2F5 | Añadir como par semántico reutilizable. |
| Series pastel | #93C5FD azul, #86EFAC menta, #FDBA74 durazno, #C4B5FD lavanda, #FCA5A5 coral, #F3DFAB crema, #CBD5E1 gris | Usar en barras y leyendas; suavizar únicamente el amarillo actual #FDE047. |
| Gráficos: texto y trazos | #1E293B texto, #246C9B línea de datos, #9A5B23 umbral, #D8E5ED cuadrícula | Etiquetas oscuras y líneas legibles. No usar pastel para texto ni umbrales. |

Los colores de estado expresan significado; los colores pastel distinguen series. Los textos de estado se conservan. No se agregan indicadores, reglas de negocio ni componentes nuevos.

### Implementación prevista

`ColorPalette.xaml` seguirá siendo la fuente de colores. Los estilos comunes definirán los estados de los botones. Una pequeña utilidad de C# permitirá leer esa misma paleta para ScottPlot, SVG y PDF, sin repetir códigos hexadecimales ni agregar dependencias. Los blancos locales pasarán a recursos; `Transparent` seguirá siendo una propiedad de composición.

El wordmark WPF ya usa la paleta. La variante blanca del logo usará el blanco compartido. El SVG incrustado del reporte conservará su geometría y tomará el azul de marca al cargarse para que una modificación de la paleta alcance también al PDF.

Comprobar compilación, resolución de recursos y contraste de estados. Revisar visualmente hover, pulsación y foco de los botones laterales si el entorno permite abrir la aplicación. No cambiar tamaños, navegación, comandos ni datos.

### Contraste calculado sobre colores sólidos

| Par | Relación |
| --- | --- |
| Blanco / azul de botón actual #3888C0 | 3,85:1 |
| Blanco / acción propuesta #246C9B | 5,69:1 |
| Blanco / hover de acción propuesto #1D5B83 | 7,30:1 |
| Texto de navegación #E7EFF3 / hover #27485F | 8,28:1 |
| Error #B42318 / #FEE4E2 | 5,45:1 |
| Éxito #287553 / #E5F2E9 | 4,84:1 |
| Advertencia #9A5B23 / #FFF0CC | 4,77:1 |

## Inventario actual: paleta central

Valores existentes antes de implementar. Cada color tiene un pincel con el mismo nombre y sufijo `Brush`. El prefijo de todos los recursos es `RocaMaya`. Los colores de ocho dígitos están en formato WPF #AARRGGBB.

| Recurso | Valor actual |
| --- | --- |
| RocaMayaBluePrimary | #58B8E8 |
| RocaMayaBlueBright | #68C8E8 |
| RocaMayaBlueSecondary | #3888C0 |
| RocaMayaBlackPrimary | #080818 |
| RocaMayaBlackPure | #080808 |
| RocaMayaCream | #EFE5D0 |
| RocaMayaDanger | #B42318 |
| RocaMayaDangerSoft | #FEE4E2 |
| RocaMayaSurface | #F3F8FB |
| RocaMayaBlueSurface | #EAF5FB |
| RocaMayaBlueSelected | #D6ECF7 |
| RocaMayaBorder | #C8DCE8 |
| RocaMayaDivider | #D8E5ED |
| RocaMayaTextSecondary | #526A7A |
| RocaMayaNavigation | #193A52 |
| RocaMayaNavigationHover | #27485F |
| RocaMayaSuccess | #287553 |
| RocaMayaSuccessSoft | #E5F2E9 |
| RocaMayaWarning | #9A5B23 |
| RocaMayaWarningSoft | #FFF0CC |
| RocaMayaNavigationText | #E7EFF3 |
| RocaMayaNavigationMuted | #B7CBD8 |
| RocaMayaNavigationBadge | #224761 |
| RocaMayaOverlay | #BFF3F8FB |
| RocaMayaChartBlue | #93C5FD |
| RocaMayaChartMint | #86EFAC |
| RocaMayaChartPeach | #FDBA74 |
| RocaMayaChartLavender | #C4B5FD |
| RocaMayaChartCoral | #FCA5A5 |
| RocaMayaChartCream | #FDE047 |
| RocaMayaChartSlate | #CBD5E1 |
| RocaMayaChartText | #1E293B |
| RocaMayaInstitutionalNavy | #1E3A5F |
## Inventario actual: las 20 pantallas y ventanas

La columna de recursos omite el prefijo `RocaMaya` y el sufijo `Brush`; sus valores están en la tabla anterior. También aplican los estilos compartidos de AppPresentation.xaml y ReportPresentation.xaml. Ninguna vista define códigos hexadecimales directamente.

| Archivo en Views | Recursos de paleta usados directamente | Colores locales |
| --- | --- | --- |
| AccountingView.xaml | BlackPrimary, BlueSelected, BlueSurface, Border, Divider, Surface, TextSecondary, Warning | Transparent, White |
| AuthorizationCodeWindow.xaml | BlackPrimary, BluePrimary, BlueSurface, Border, Surface, TextSecondary | White |
| CashCheckoutWindow.xaml | BlackPrimary, BluePrimary, BlueSecondary, BlueSurface, Border, Surface, TextSecondary | Transparent, White |
| CashSessionWindow.xaml | BlackPrimary, BluePrimary, BlueSurface, Border, Surface, TextSecondary | White |
| CreditPaymentWindow.xaml | BlackPrimary, BluePrimary, BlueSecondary, BlueSurface, Border, Surface, TextSecondary | Transparent, White |
| CreditsView.xaml | BlackPrimary, BluePrimary, BlueSecondary, BlueSelected, BlueSurface, Border, Divider, Surface, TextSecondary | Transparent, White |
| CustomerEditWindow.xaml | BlackPrimary, BluePrimary, BlueSurface, Border, Danger, Surface, TextSecondary | White |
| CustomerPickerWindow.xaml | BlackPrimary, BluePrimary, BlueSecondary, BlueSurface, Border, Danger, Surface, TextSecondary | Transparent, White |
| CustomersView.xaml | BlackPrimary, BluePrimary, BlueSurface, Divider, Surface, TextSecondary | White |
| DashboardView.xaml | BlackPrimary, BlueSecondary, BlueSurface, Border, Divider, Surface, TextSecondary | White |
| InventoryView.xaml | BlackPrimary, BluePrimary, BlueSecondary, BlueSelected, BlueSurface, Border, Divider, Surface, TextSecondary | White |
| MainWindow.xaml | BlackPrimary, BlackPure, BluePrimary, BlueSecondary, Cream, Danger | Transparent |
| PosView.xaml | BlackPrimary, BlueSecondary, BlueSurface, Border, Danger, DangerSoft, Divider, Overlay, Success, Surface, TextSecondary | White |
| ProductEditWindow.xaml | BlackPrimary, BluePrimary, BlueSurface, Border, Danger, Surface, TextSecondary | White |
| PurchasesView.xaml | BluePrimary, BlueSecondary, BlueSurface, Border, Divider, Surface, TextSecondary | Transparent, White |
| SalesView.xaml | BlackPrimary, BlueSecondary, Border, Divider, Surface, TextSecondary | Transparent, White |
| SettingsView.xaml | Border, Surface | Transparent, White |
| ShellWindow.xaml | BlueSecondary, Danger, Navigation, NavigationBadge, NavigationHover, NavigationMuted, NavigationText, Surface | Transparent, White |
| SupplierEditWindow.xaml | BlackPrimary, BluePrimary, BlueSurface, Border, Danger, Surface, TextSecondary | White |
| SuppliersView.xaml | BlackPrimary, BluePrimary, BlueSecondary, BlueSelected, BlueSurface, Border, Divider, Surface, TextSecondary | White |
## Inventario actual: estilos, gráficos, logos y reportes

| Archivo | Colores o comportamiento local |
| --- | --- |
| Assets/AppPresentation.xaml | White en botones, campos, fechas y tablas; Transparent en plantillas. Botones generales aplican una capa azul de opacidad 0,15 en hover y 0,30 al pulsar, incluso a acciones destructivas. |
| Assets/ReportPresentation.xaml | Colores mediante recursos. El wordmark usa BluePrimaryBrush. |
| Assets/RocaMayaLogo.xaml | #FFFFFF escrito en 9 piezas del logo blanco. |
| Assets/ReportWordmark.svg | #58B8E8 escrito en 2 rellenos del logo del PDF. |
| Views/ShellWindow.xaml | NavigationButtonStyle no define plantilla ni estados: hamburguesa y cerrar sesión conservan el hover del tema Windows. Los elementos del menú sí declaran NavigationHoverBrush. |
| Views/AccountingView.xaml.cs | #3888C0 línea, #9A5B23 umbral, #D8E5ED cuadrícula; colores directos en ScottPlot. |
| Services/Reports/ReportChart.cs | Series #3888C0, #9A5B23, #287553; título #080818; cuadrícula #D8E5ED; ejes #526A7A; texto restante hereda negro de SVG. No utiliza la paleta pastel declarada. |
| Services/Reports/ReportDocument.cs | Constantes #3888C0, #EAF5FB, #C8DCE8; texto #080818. |
| Services/Reports/TableReportDocument.cs | #FFFFFF para filas normales, más constantes heredadas del documento. |
| Services/Reports/ReportPaginator.cs | Brushes.White para el papel de la previsualización. |

BlueBright, SuccessSoft, WarningSoft, InstitutionalNavy y los siete colores de series pastel no tienen consumidores en las pantallas actuales. ChartText se usa en los estilos de gráficos, pero estos estilos no son el origen de los colores de ScottPlot ni del SVG de barras.

Las páginas HTML de docs son documentación histórica y contienen colores de sus propios diagramas. No forman parte de las pantallas de la aplicación; no se cambiarán como parte del branding del sistema.
