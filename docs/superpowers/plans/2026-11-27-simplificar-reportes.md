# Simplificación de reportes

Objetivo: refactorizar únicamente la presentación y salida de reportes para usar datos preparados, código directo y ninguna dependencia del prototipo o de los ViewModels.

- [x] Mantener un documento base con encabezado de empresa, período, pie y logo.
- [x] Reutilizar la tabla genérica para indicadores y situación financiera; consumir resultados de servicios.
- [x] Conservar gráficos de barras con escape XML y formato numérico independiente de la cultura del sistema.
- [x] Simplificar PDF e impresión: recibir documentos concretos, conservar guardado atómico y capacidades de impresora, retirar callbacks y mensajes visuales de error dentro del servicio.
- [x] Revisar sintaxis, dependencias y código mediante lectura independiente, sin compilar ni ejecutar el proyecto.

Restricciones: no comentarios C#, no nuevas dependencias, no cambios en modelos o servicios de negocio, no eliminar funciones de impresión/exportación. Los casos sin registros son válidos. La paginación, dimensiones de impresora y caracteres especiales requieren tratamiento aunque los datos comerciales ya estén validados. No renderizar PDF ni ejecutar pruebas durante esta fase por instrucción vigente del usuario.

Decisiones: nombre de empresa obligatorio al construir documentos; el programa proporcionará Configuracion.NombreEmpresa. Los indicadores muestran los resultados del período, sin inventar tendencias históricas que el resultado actual no contiene. Los documentos especializados derivan de la tabla común. Los llamadores de ViewModels antiguos se adaptarán en la etapa correspondiente.

Validación: ocho archivos analizados con el parser de sintaxis de Roslyn; sin errores sintácticos. Revisión independiente por lectura sin hallazgos importantes. No se compilaron fuentes, no se ejecutó el proyecto ni se generaron documentos PDF durante esta etapa. ReportPaginator conserva el tratamiento del rango y dimensiones de impresora exigido por WPF.
