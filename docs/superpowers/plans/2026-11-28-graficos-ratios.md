# Restauración de gráficos de ratios

Solicitud: recuperar los gráficos por ratio con ScottPlot, datos actuales, diseño anterior y código simple; retirar Dapper y ClosedXML. Sin compilar ni ejecutar.

- [x] Recuperar desde Git el diseño anterior y revisar consultas y API de ScottPlot.
- [x] Preparar datos mensuales desde el servicio existente, sin cálculos financieros duplicados ni consultas paralelas.
- [x] Restaurar pestañas, línea con puntos, referencias, valores mensuales y explicación.
- [x] Retirar las dos dependencias sin uso.
- [x] Revisar estáticamente sintaxis, XML, eventos y cambios; revisión independiente.

Se conserva una ventana de seis meses hasta Hasta, con último mes parcial. Las tarjetas y el valor superior usan Desde–Hasta; la pantalla identifica expresamente ambos intervalos. No se modifica el esquema ni se agregan datos ficticios. Las pruebas de compilación, ejecución y apariencia quedan pendientes por instrucción del usuario.

Validación: 114 archivos C# analizados con ParseText sin errores de sintaxis; XML de vista y proyecto válido; handlers de ScottPlot presentes; retiro de paquetes confirmado; git diff --check sin incidencias. API contrastada por lectura con la fuente oficial de ScottPlot 5.1.59. La revisión independiente no encontró errores concretos en datos, integración o ciclo de los controles. No se ejecutaron aplicación, gráficos, EF ni pruebas.
