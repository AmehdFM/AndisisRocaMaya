# Roca Maya — Control de calidad v0.9.0

Todos los criterios obligatorios deben cumplirse. Pendiente no equivale a aprobado. N/A requiere justificación. Adjuntar evidencia: comando ejecutado, captura, PDF, medición, resultado esperado/obtenido.

## Identidad y consistencia
- [ ] Logotipo original sin deformaciones
- [ ] Colores desde tokens
- [ ] Tipografía y pesos aprobados
- [ ] Iconografía consistente
- [ ] Radios y bordes estándar

## Distribución y aprovechamiento
- [ ] Márgenes y separaciones correctos
- [ ] Sin contenedores innecesarios
- [ ] Contenido principal expansivo
- [ ] Sin recortes ni superposiciones
- [ ] Adaptación a tamaño de ventana

## Interacción y productividad
- [ ] Acciones principales identificables
- [ ] Teclado y tabulación correctos
- [ ] Foco visible
- [ ] Confirmación de acciones críticas
- [ ] Prevención de duplicados

## Integridad funcional
- [ ] Campos originales conservados
- [ ] Filtros obligatorios disponibles
- [ ] Permisos y validaciones conservados
- [ ] Totales y cálculos correctos
- [ ] Exportación e impresión funcionales

## Documentos y reportes
- [ ] Encabezado institucional correcto
- [ ] Logo original y filtros aplicados
- [ ] Encabezados de tabla repetidos
- [ ] Totales y paginación correctos
- [ ] Sin recortes al imprimir

## Calidad técnica
- [ ] Recursos visuales centralizados
- [ ] Sin duplicados injustificados
- [ ] Virtualización cuando corresponda
- [ ] Manejo correcto de errores
- [ ] Sin regresiones de rendimiento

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


## Casos adicionales
- [ ] Probar 0, 1, 50 y más de una página de registros, textos largos, importes negativos/grandes, cero y null.
- [ ] Comparar valores y resultados contables antes/después, roles y períodos cerrados.
- [ ] Probar filtros pendientes vs aplicados y exportación completa, no solo página visible.
- [ ] Confirmar operación cancelada, error, resultado incierto, reintento y doble clic.
- [ ] Probar contraste de estados, foco/selección, daltonismo y gráficos monocromos.
- [ ] Verificar logo con hash frente al recurso original, DPI y documentos reales.
- [ ] Validar JSON, aliases, generación reproducible, unidades, estilos y compilación.
