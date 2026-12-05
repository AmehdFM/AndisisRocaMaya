# 14. Salidas, reportes y documentos PDF
Carta 215.9×279.4 mm, orientación según contenido; A4/Legal o formato especial solo cuando proceda. Márgenes 10 mm, gap sección 4 mm, encabezado/contenido y contenido/pie 3 mm. Respetar área imprimible y formatos obligatorios.

**Franja institucional oscura** #193A52 con título y datos en blanco, logotipo original lateral derecho (variante compatible, sin rediseño). #1E3A5F para identidad documental en otros títulos/elementos. Cajas logo 36×15, 48×20, 60×25 mm; conservar aspecto. Identificar empresa, reporte, período/corte, filtros aplicados, moneda, fecha/hora, usuario, cantidad de registros, RTN/dirección/teléfono cuando corresponda; nunca inventar ni eliminar campos fiscales.

| Elemento | pt | Peso |
| --- | --- | --- |
| Title | 18 | 700 |
| FeaturedTotal | 16 | 700 |
| Section | 14 | 600 |
| Subtitle | 12 | 500 |
| Subsection | 12 | 600 |
| Body | 11 | 400 |
| Subtotal | 11 | 600 |
| TableHeader | 10 | 600 |
| TableCell | 10 | 400 |
| DenseTableCell | 9 | 400 |
| ChartLabel | 9 | 400 |
| Footer | 9 | 400 |
| Metadata | 9 | 400 |
Segoe UI preferida; comprobar disponibilidad e incrustación; Noto Sans alternativa. Cifras tabulares cuando soportadas. Tablas documentales adaptativas: encabezado claro #EAF0F5/#193A52, filas alternadas; modo económico monocromático #EDEDED/#F7F7F7. Franja institucional en modo económico debe traducirse a gris con contraste.

| Tabla | Compacta | Normal |
| --- | --- | --- |
| Fuente pt | 9 | 10 |
| Fila mín. mm | 5 | 6 |
| Encabezado mín. mm | 6 | 7 |
| Padding H mm | 2 | 2 |
| Padding V mm | 0.8 | 1 |
| Divisor pt | 0.5 | 0.5 |
Sin truncar datos, importes a derecha. Páginas siguientes encabezado compacto, encabezados de columna repetidos, grupos y subtotales juntos cuando quepan, filas completas cuando posible, evitar páginas vacías, no dividir gráfico. Total general al final; firmas solo si requeridas, distinguir subtotales con peso/separadores. Página X de Y; pie institucional izquierda y numeración derecha, alto ref. 6 mm, 9 pt, separador 0.5 pt.

Gráficos pastel y variante gris con etiquetas/contornos; leyendas arriba. Cajas 80×50, 120×75, 180×100 mm; vector preferido, raster 300 DPI referencia. Mostrar unidades y valores exactos mediante tabla o etiquetas. PDF independiente de paginación de pantalla: exportación completa incluye conjunto filtrado, salvo alcance explícito. Nombres RocaMaya_<Reporte>_<FechaISO>.pdf; evitar sobrescritura no autorizada. Excel conserva tipos, solo donde implementado/requerido. Vista previa e impresión existentes se preservan. Cuatro patrones: tabular, financiero, analítico, documento individual. No duplicar cálculos en QuestPDF. Verificar requisitos fiscales en código y fuentes autorizadas antes de cambiar documentos oficiales.

**Registro de aprobación:** 14.1 D, 14.2 A, 14.3 C, 14.4 A, 14.5 A, 14.6 D, 14.7 A, 14.8 A, 14.9 C, 14.10 B, 14.11 A, 14.12 A, 14.13 A, 14.14 A.


## Implementación en el repositorio
La auditoría f258cfc identifica `SistemaRocaMaya/Services/Reports/ReportDocument.cs`, `ReportChart.cs` y `TableReportDocument.cs`. `ReportDocument` ya carga un logotipo embebido, usa Carta y orientación horizontal configurable, margen 36 pt y texto 10 pt. `ReportChart` declara tres colores y construye SVG. Verificar estado actual antes de modificar. Migrar primero base común y luego generadores, preservando modelos y consultas. Convertir mm a puntos con mm × 72 / 25.4 (10 mm ≈ 28.35 pt); usar API de unidad explícita si la versión instalada lo admite. No usar 10 pt como margen de 10 mm. Repetir encabezados y validar contenido en páginas múltiples, importes largos, sin resultados, impresión y escala de grises. Revisar dependencias, licencias y fuentes del proyecto sin instalar paquetes automáticamente. No alterar generación fiscal ni métodos de cálculo. Usar snapshot de consulta aplicada para PDF/Excel.

## Secuencia de implementación
1. Inventariar generadores y consumidores; capturar muestras actuales.
2. Introducir tema tipado, Header/Footer/Filters/Table/Totals reutilizables; adaptar base existente, no duplicar arquitectura.
3. Sustituir colores y dimensiones de gráficos, comprobar SVG y tipografía.
4. Migrar plantillas por reporte preservando campos, orden, alcance y totales.
5. Verificar documentos de una y muchas páginas, orientación, logo original y salida física.
