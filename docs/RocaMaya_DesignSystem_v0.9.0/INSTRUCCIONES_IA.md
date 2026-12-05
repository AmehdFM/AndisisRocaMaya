# Instrucciones para el agente de refactorización — Roca Maya

## Misión
Refactoriza la capa de presentación WPF y branding de Roca Maya, y posteriormente sus reportes QuestPDF, siguiendo estrictamente Roca Maya Design System v0.9.0. No reescribas la aplicación ni modifiques su lógica de negocio. El resultado debe ser compacto, limpio, profesional, legible y funcional.

## Lectura y precedencia
Lee `RocaMaya_DesignSystem.html` (15 puntos consolidados), `RocaMaya_DesignTokens.json` (valores y referencias), `BrandGuidelines.md`, `ComponentCatalog.md`, `WPF_ImplementationGuide.md`, `QuestPDF_ImplementationGuide.md`, `ScreenRequirements.md`, `MigrationPlan.md`, `QualityChecklist.md`, `CHANGELOG.md`. Usa `Referencia/Auditoria-branding-Roca-Maya.html` únicamente como inventario de la revisión anterior f258cfc, no como nuevo estándar. Revisa el código actual antes de asumir rutas o comportamientos. Los recursos `Branding/` son copias exactas extraídas de la auditoría; cotejar con el repositorio antes de reemplazar nada.

Las elecciones definitivas en CHANGELOG y las reglas consolidadas prevalecen sobre prototipos anteriores. Los valores de componente específicos prevalecen sobre valores generales; los requisitos funcionales, de seguridad y legales prevalecen sobre estética. Si un dato faltante o conflicto afecta comportamiento, documentarlo y pedir decisión antes de modificarlo. No inferir nuevos requisitos de ejemplos ficticios.

## Restricciones no negociables
- Mantener logotipo, tipografía gráfica, geometría y proporciones originales; recolores solamente cuando necesarios y aprobados.
- Mantener datos, modelos, bindings, comandos, eventos, permisos, validaciones, cálculos, impuestos, flujos POS/caja/crédito, filtros, formatos y reportes existentes. No cambiar esquema de base de datos ni API por motivos visuales.
- Utilizar paleta y tokens centralizados; no hardcodear valores en vistas salvo excepción justificada. Generar recursos XAML/C# desde JSON común sin procesamiento repetido en runtime. No modificar archivos generados manualmente.
- Tablas: alternancia blanco/#F4F7FA; header #193A52/blanco; selección suave con lateral; paginación tradicional; importes completos; totales inequívocos. Botones de texto sin icono decorativo; acciones compactas de tabla/iconos autorizados. KPI compartidos y tendencias reales; leyenda superior. Navegación lateral contraíble, modales para pantallas relacionadas. Reportes con franja institucional y logo lateral original.
- Priorizar espacio disponible; no aumentar márgenes, agregar decoraciones ni ocultar filtros/acciones obligatorios. No introducir dependencias ni controles nuevos sin necesidad y validación.
- No inventar datos, capturas, pruebas ni resultados. No publicar, desplegar, fusionar o eliminar trabajo ajeno sin autorización.

## Primer lote solicitado
1. Inspeccionar estado Git, solución, proyectos, arquitectura, recursos compartidos, vistas y reportes. Comparar con auditoría. Registrar diferencias y requisitos por pantalla.
2. Ejecutar compilación/pruebas existentes si el entorno lo permite; registrar comandos, resultados y bloqueos. No afirmar validación WPF si no hay Windows.
3. Proponer ubicación de tokens y estrategia de generación, migración de estilos existentes y compatibilidad. Identificar un catálogo piloto representativo.
4. Implementar fundamentos y componentes reutilizables del piloto, sin alterar lógica; verificar compilación y comportamiento. No extender automáticamente a todas las pantallas sin verificar el piloto.
5. Presentar resumen del lote: archivos cambiados, decisiones aplicadas, evidencia, pendientes y siguiente fase. Continuar por `MigrationPlan.md`.

## Salida por tarea
- Alcance y archivos analizados/modificados.
- Decisiones del Design System aplicadas y excepciones justificadas.
- Comparación funcional antes/después, pruebas y resultados reales.
- Bloqueos, incertidumbres y requisitos no verificados.
- Próximo lote recomendado.

El objetivo es alcanzar 1.0.0 cuando la implementación esté validada, no simplemente cuando la UI se parezca a los prototipos.
