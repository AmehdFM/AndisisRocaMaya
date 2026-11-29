# Servicios con EF Core SQLite

Objetivo: implementar las trece interfaces y servicios aprobados en la conversación, conservando los modelos y la interfaz existente.

Restricciones: código simple, sin comentarios en C#, sin repositorios adicionales, sin ejecutar ni compilar el proyecto durante esta fase. Conservar Reports y OperationalDemoStore mientras las pantallas dependan de ellos.

- [x] Crear contratos, resultados de consultas y utilidades pequeñas de transacciones y contraseñas.
- [x] Implementar configuración, autenticación, usuarios y catálogos.
- [x] Implementar inventario PEPS, caja y contabilidad.
- [x] Implementar compras, ventas y créditos en transacciones compartidas.
- [x] Implementar las consultas de reportes con datos persistidos.
- [x] Revisar estáticamente firmas, dependencias y casos límite; realizar revisión independiente sin ejecutar el proyecto.

Decisiones: cada operación principal controla su transacción y comparte AppDbContext con sus colaboradores. Los abonos consumen primero el interés registrado y después el capital; no se devenga interés sin una regla aprobada. Los impuestos recibidos por detalle son importes explícitos, no se infiere que todos los productos sean gravados. Las salidas de venta se desglosan por capas PEPS para conservar el costo unitario de cada capa en FacturaVentaDetalle. No se admiten fechas retroactivas que alteren capas ya consumidas. Los asientos automáticos utilizan códigos de cuenta de sistema definidos en ContabilidadService y requieren cuentas y períodos configurados; no se crean silenciosamente. Los estados financieros se calculan a partir de asientos, no por diferencias para forzar el balance.

Validación: lectura y comprobación estática, sin build ni pruebas de ejecución por instrucción del usuario. El proyecto conserva referencias pendientes a modelos eliminados en la fase anterior.

Resultado: trece interfaces, trece servicios y ochenta métodos correspondientes; dos utilidades internas y tipos de resultados sin dependencias de WPF. El análisis sintáctico de Roslyn y la correspondencia de contratos se comprobaron sin compilar. La revisión independiente encontró dos defectos: clasificación de cuentas reservadas y duplicidad de asientos por movimiento de caja. Ambos se corrigieron y el revisor confirmó las correcciones mediante lectura. Ver `docs/servicios.md` para reglas, configuración previa y límites.
