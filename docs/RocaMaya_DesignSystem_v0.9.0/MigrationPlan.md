# Roca Maya — Plan de migración v0.9.0

No realizar una reescritura masiva ni cambiar cálculos o almacenamiento. Partir de la rama actual y revisar cambios del usuario. Cada fase tiene evidencia y salida propia.

| Fase | Trabajo | Criterio de salida |
| --- | --- | --- |
| 1 | Inventario: comparar auditoría vs código, localizar recursos/vistas/reportes, crear línea base visual y funcional | Fichas completas y build/tests de base registrados |
| 2 | Fundamentos: tokens, generador, validación y compatibilidad de recursos | JSON válido, XAML/C# generado, compilación |
| 3 | Componentes: botones, entradas, tablas, KPI, gráficos; piloto de catálogo | Piloto funcional con comparación visual y datos |
| 4 | Shell: menú contraíble, header, distribución y patrones | Navegación/permisos y DPI verificados |
| 5 | Modales, validación, notificaciones y estados | Teclado, foco, confirmaciones y fallos verificados |
| 6 | Migrar catálogos, consultas, formularios y operaciones; caja/contabilidad con especial cuidado | Fichas por vista, regresión de lógica y totales |
| 7 | QuestPDF y salidas, base común y plantillas por generador | PDF/Excel/impresión verificados con filtros reales |
| 8 | Calidad, rendimiento, accesibilidad y documentación | Todos los obligatorios aprobados con evidencia; 1.0.0 solo entonces |

## Método por lote
1. Leer ficha, revisar dependencias y pruebas.
2. Definir alcance y archivos; si hay conflicto de requisitos, señalarlo antes de cambiar comportamiento.
3. Implementar únicamente cambios del lote con recursos compartidos.
4. Compilar, probar y comparar antes/después.
5. Informar cambios, evidencia y limitaciones; mantener cambios pequeños y reversibles.

No ejecutar reset/clean destructivos ni sobrescribir trabajo del usuario. No agregar dependencias sin verificar compatibilidad, licencia y necesidad. Mantener los cambios visuales separados de modificaciones de dominio. No publicar, fusionar ni desplegar sin autorización.
