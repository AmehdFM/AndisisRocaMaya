# Acceso de empleado, navegación y ventas por caja

Fecha: 2026-12-04. Estado: aprobado por el usuario e implementado.

## Objetivo y límites

Aplicar los cambios pedidos al acceso de empleado y al reporte existente de ventas. Código simple y legible, sin dependencias nuevas ni modificaciones del esquema de base de datos. Reutilizar la paleta y los estilos del sistema. El acceso de gerencia conserva su formulario y validación.

## Enfoque elegido

Reutilizar las pantallas, servicios y registros existentes. El usuario eligió asociar las ventas a crédito mediante el horario de la sesión; agregar una referencia entre factura y sesión requeriría cambiar la base y no resolvería por sí sola el historial existente, por lo que se descartó.

## Acceso y navegación

- Mostrar `EJM: 0000` en el campo de empleado cuando esté vacío y sin foco. Dar foco al botón de acceso al abrir ese modo, para mostrar el ejemplo inicialmente.
- Al intentar iniciar sesión con el código vacío, conservar la validación actual y pasar el foco al botón para que el ejemplo vuelva a verse. Las demás validaciones se conservan.
- Eliminar DashboardView, su code-behind, DashboardViewModel y sus referencias. Retirar Resumen y Caja de las secciones de gerencia. Gerencia abrirá en Ventas; los empleados conservarán Caja.
- El cierre de sesión de gerencia no abrirá el conteo de Caja. Los empleados conservarán el flujo actual de conteo y cierre.

## Reporte de ventas

- Adaptar SalesView, que actualmente presenta «Ventas en efectivo por turno».
- Un único ComboBox de mes mostrará mes y año. Incluirá los meses con sesiones registradas y el mes actual, seleccionado inicialmente.
- A la izquierda, lista de aperturas del mes. Cada entrada tendrá únicamente día de la semana, fecha, hora de apertura y hora de cierre. Cada apertura se lista por separado si hay varias en una fecha. Una sesión abierta mostrará «En curso» en el cierre.
- La selección abrirá el panel derecho con todas las ventas de esa sesión: contado y crédito. Cada factura ocupará una fila con folio, hora, productos con sus cantidades, total de la venta y forma de pago. Se mantendrá el total una sola vez por factura.
- Debajo de la tabla, cuatro tarjetas en dos columnas: Fondo inicial; Total efectivo (solo ventas al contado de esa sesión); Esperado (fondo inicial + total efectivo); Contado al cierre (o «Pendiente» si no se ha cerrado).
- El esperado del reporte es la suma pedida; el cálculo operativo de Caja que incluye otros ingresos y egresos conserva sus reglas.
- Antes de seleccionar una sesión se mostrará una indicación para seleccionarla. Al cambiar de mes se limpiará la selección y su detalle. Los meses y sesiones sin ventas mostrarán sus listas vacías sin datos ficticios.
- Reutilizar los botones actuales de exportar PDF e imprimir, con las mismas facturas y cuatro importes del reporte.

## Consulta y comprobaciones

Las ventas al contado tienen movimientos vinculados a la sesión. Las de crédito se ubican por su fecha y hora dentro de la secuencia de aperturas; el servicio de ventas exige que exista una caja abierta al registrar cualquier venta. Se contemplarán aperturas repetidas en un día y sesiones que crucen medianoche, sin crear datos históricos ni nuevas relaciones.

Comprobar placeholder y foco vacío, navegación de ambos roles, permisos de Caja, filtrado de meses y años, ventas con varios productos, contado y crédito, sesiones sin ventas o abiertas, suma del esperado y equivalencia de pantalla/PDF. Compilar y revisar la distribución renderizada a 1366 × 768 y al tamaño mínimo.
