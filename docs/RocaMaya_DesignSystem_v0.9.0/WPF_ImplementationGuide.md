# Roca Maya — Guía WPF v0.9.0

## Alcance
Refactorización de presentación, estilos, layout y branding; no reescribir lógica de negocio, persistencia, permisos, cálculos ni contratos. No mover proyectos indiscriminadamente. Confirmar arquitectura y rama actual. La auditoría identifica `Assets/ColorPalette.xaml`, `Assets/ReportPresentation.xaml`, `Assets/RocaMayaLogo.xaml` y 20 vistas. Estos son puntos de partida, no prueba del estado actual.

## Organización propuesta
```text
DesignSystem/
  Tokens/                 JSON fuente
  Branding/               recursos originales
  Wpf/
    Generated/            ResourceDictionary generados
    Foundations/          Typography, Spacing, Geometry, Layout, Motion
    Components/           Buttons, Inputs, DataGrid, Indicators, Charts, Dialogs, Notifications
    Layouts/              ApplicationShell, PageHeader, PageContent, PageFooter
    Patterns/             CatalogPage, TransactionPage, ReportPage, DashboardPage, MaintenanceForm, SelectionDialog
    Themes/               recursos de tema
  Reports/
    Generated/
    Foundations/
    Components/
    Templates/
  Tools/                  TokenGenerator, TokenValidator
  Tests/                  TokenTests, VisualTests, ReportTests
  Documentation/
```
La distribución física puede ajustarse a los proyectos existentes. El JSON único de esta entrega puede separarse por categorías en el repositorio sin duplicar fuente de verdad. Generación determinista de recursos XAML y C#, validar alias, ciclos, tipos, unidades y claves; no depender de JSON en tiempo de ejecución. Mantener compatibilidad mediante aliases para recursos existentes durante transición. No editar archivos generados manualmente.

## Implementación
- Identificar estilos implícitos, `BasedOn`, templates, recursos compartidos y referencias estáticas/dinámicas. Orden de diccionarios correcto; preservar precedencia y bindings.
- Aplicar `MinHeight` en vez de altura rígida cuando el texto pueda crecer. Usar `Grid` Auto/* para regiones, evitar stacks que midan la tabla con infinito o scroll externo que deshabilite virtualización. WPF usa DIP y escalado; no convertir a px en XAML.
- Centralizar `FontFamily`, tamaño, peso y brush; `Typography.NumeralAlignment="Tabular"` donde resulte compatible; verificar pesos disponibles. LineHeight no se aplica indiscriminadamente a controles que no tienen esa propiedad.
- Iconos vectoriales lineales, usar recursos originales de marca; `Stretch="Uniform"`. Revisar resolución del ICO y variantes WPF reales antes de sustituirlas.
- Estilos de DataGrid con alternancia, encabezado oscuro, selección lateral, focus visible, plantillas de celdas y acciones. Preservar ItemsSource, SelectedItem, comandos, eventos, columnas editables, formato y validaciones. Probar virtualización y reciclaje según control.
- Implementar diálogos como ventanas con propietario, retorno de resultado, enfoque y teclado correctos. Evitar reentradas y duplicaciones durante operaciones asíncronas.
- No convertir colores a un tema oscuro general: navegación oscura y área de trabajo clara es la identidad aprobada.
- No reemplazar listas, grids o controles especiales sin comprobar interacción existente. Especial atención a caja, teclado numérico, F11/Esc, permisos y confirmaciones.
- Mantener exportaciones e impresión originales; el botón agrupado solo reorganiza acciones existentes.

## Criterio de salida
Compilar y ejecutar pruebas antes y después de cada lote; reportar resultados reales, no inventar ejecuciones. Si Windows/WPF no está disponible, declarar bloqueo y proporcionar instrucciones de verificación. Ver catálogo, requisitos, migración y calidad.
# 15. Consolidación técnica y control de calidad
Versión documental 0.9.0; 1.0.0 solo tras implementación validada. Principios: optimizar espacio, consistencia, claridad, integridad funcional, identidad original, productividad, centralización y accesibilidad. Prevalecen elecciones finales sobre prototipos descartados. La escala compacta y su interlineado armonizado están en 05; 8 DIP margen/padding salvo componentes específicos. Los tokens JSON constituyen fuente de verdad; tres niveles: primitivo, semántico, componente. Generar recursos XAML y C# antes de ejecución, no interpretar JSON al abrir cada ventana. La estructura de carpetas es propuesta adaptable a solución existente.

Fases: inventario, fundamentos, componentes, shell/layout, modales/estados, migración por pantalla, reportes, calidad. Comenzar por catálogo representativo después de inventario y línea base. Cada pantalla requiere ficha antes y después, con controles, permisos, datos, filtros, exportación, validaciones y comparación visual. Revisar tests de regresión, DPI, contraste, rendimiento e impresión.

| Objetivo inicial (no medido) | ms |
| --- | --- |
| ButtonFeedback | 100 |
| CachedNavigation | 300 |
| SimpleDialogOpen | 300 |
| LocalSort1000 | 200 |
| LocalSearch1000 | 200 |
| ShowLoadingAfter | 300 |
Objetivos de rendimiento sujetos a medición en equipos reales; no constituyen garantías. Pruebas 1024×768 a 100%; 1280×720 a 100/125%; 1366×768 y 1920×1080 a 100/125/150%; 2560×1440 a 100/150%; 3840×2160 a 150/200%. Casos inferiores a ventana objetivo 1024×640 DIP sirven para encontrar limitaciones. Contraste normal 4.5:1, elementos esenciales no textuales 3:1 o señales alternativas. Ver QualityChecklist.md.

Entregables: HTML maestro, JSON, guías Markdown, paquete ZIP. Se añade instrucción para IA, auditoría original y copia exacta de recursos embebidos como referencia. No se incluye código implementado ni se afirma haber ejecutado Roca Maya, compilado XAML o generado reportes reales.

**Registro de aprobación:** 15.1 A, 15.2 A, 15.3 A, 15.4 C, 15.5 A, 15.6 A, 15.7 A, 15.8 A, 15.9 A, 15.10 A, 15.11 A, 15.12 A, 15.13 A.
