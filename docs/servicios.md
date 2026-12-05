# Servicios con EF Core y SQLite

Las trece interfaces están en `SistemaRocaMaya/Services/Interfaces` y sus implementaciones en `SistemaRocaMaya/Services`. No dependen de WPF ni del almacén de demostración.

## Uso del contexto

Crear los servicios de una operación con la misma instancia de `AppDbContext`. No ejecutar operaciones paralelas sobre ella. Liberar el contexto al terminar su ámbito; no mantenerlo como singleton durante toda la aplicación.

`OperacionDatos` abre una transacción para la operación principal. Cuando compra, venta o crédito llaman a inventario, caja o contabilidad, los colaboradores participan en esa misma transacción. Si falla, se revierte y se limpia el seguimiento del contexto. Los colaboradores deben propagar sus excepciones.

La composición de servicios y su conexión con las pantallas están implementadas. DatabaseInitializer aplica las migraciones y llama a InitialDataLoader antes del acceso. Los servicios de negocio no inicializan la base. Ver docs/inicializacion.md.

## Configuración previa

Registrar la configuración de empresa y el tipo de período mediante `ConfiguracionService`. Registrar usuarios mediante `UsuarioService` y sus contraseñas como entrada de texto; el servicio guarda un hash PBKDF2 con sal aleatoria. Los códigos de empleado y de autorización tienen métodos propios para cambiarlos, sin escribir hashes desde la interfaz.

Crear las cuentas de sistema necesarias, activas, con `EsCuentaSistema = true`:

| Código | Uso | Tipo | Naturaleza |
| --- | --- | --- | --- |
| 1101 | Caja | Activo | Deudora |
| 1102 | Capital de cuentas por cobrar | Activo | Deudora |
| 1103 | Inventario | Activo | Deudora |
| 1104 | ISV de compras | Activo | Deudora |
| 2101 | Proveedores | Pasivo | Acreedora |
| 2102 | ISV de ventas | Pasivo | Acreedora |
| 4101 | Ventas | Ingreso | Acreedora |
| 4102 | Intereses cobrados | Ingreso | Acreedora |
| 5101 | Costo de ventas | Costo | Deudora |

Los indicadores utilizan códigos que empiezan por `11` para activos corrientes y por `21` para pasivos corrientes. Respetar esa clasificación al definir otras cuentas. Los reportes no suman saldos jerárquicos calculados: agregan los movimientos efectivamente registrados en cada cuenta.

Crear un período contable abierto para la fecha de las operaciones. Sus fechas deben coincidir con el tipo configurado: mensual, trimestral, semestral o anual calendario. Registrar saldos iniciales y aportes mediante asientos con sus cuentas de contrapartida. El fondo físico de apertura de caja no crea una aportación contable automáticamente.

## Operaciones

- Clientes, proveedores y productos: los servicios validan los datos y códigos; las existencias iniciales se registran por compras, no editando la cantidad del catálogo.
- Compras: guardar factura y detalles, registrar existencias, generar egreso si es al contado y generar el asiento en una transacción. No requieren caja abierta; si está cerrada, el egreso se conserva sin sesión asociada.
- Ventas: comprobar caja y existencias, consumir PEPS, guardar factura y detalles, crear crédito o ingreso de caja y generar el asiento en una transacción.
- Créditos: una factura puede originar un crédito; el capital coincide con el total de la venta y el vencimiento se proporciona explícitamente.
- Abonos: aplicar primero el interés ya registrado y después el capital; guardar el abono, ingreso de caja y asiento en una transacción. Gerencia puede registrarlos con caja cerrada, conservando el ingreso sin sesión asociada. El empleado mantiene el requisito de caja abierta.
- Caja: una sesión abierta a la vez; los movimientos incluyen ventas, abonos, compras y otros ingresos/egresos. El cierre calcula efectivo esperado y diferencia contra el conteo.
- Contabilidad: cada asiento debe estar balanceado, utilizar cuentas activas y pertenecer a un período abierto. Un documento no puede contabilizarse dos veces.
- Reportes: consultas de diario, mayor, ventas por sesión, Kardex, resultados, situación financiera, antigüedad de saldos, indicadores e historial por proveedor.

Los movimientos libres de caja requieren un asiento explícito con las cuentas de contrapartida mediante `RegistrarAsientoAsync`; no se infiere una cuenta a partir del texto del concepto. Para guardar movimiento y asiento como una sola operación, el llamador debe abrir una transacción compartida. `RegistrarMovimientoCajaAsync` reutiliza el asiento de la factura o abono vinculado, o consulta el asiento explícito de un movimiento libre.

## Reglas actuales

- Importes con hasta dos decimales. Los detalles reciben el impuesto como importe explícito; el servicio recalcula subtotales y totales. No se aplica ISV indiscriminadamente a todo el catálogo.
- Una venta se desglosa en detalles por cada capa PEPS consumida, conservando su costo unitario. El impuesto de la línea original se distribuye sin cambiar su total.
- Se rechazan movimientos retroactivos que alterarían el orden del inventario ya consumido.
- No se devengan intereses nuevos: aún falta definir fórmula y periodicidad. La tasa se conserva como dato y los créditos nuevos comienzan con interés devengado cero.
- La antigüedad de saldos se calcula por crédito y fecha de vencimiento. Los reportes históricos descuentan únicamente abonos hasta la fecha consultada.
- Los estados financieros provienen de asientos, no de cifras calculadas para forzar el balance. Las diferencias físicas de caja se conservan para revisión; no generan un ajuste contable automático.
- Los permisos de empleado están guardados en configuración. Su aplicación a las acciones de las pantallas y el flujo de autorización se conectarán al reemplazar el acceso anterior.

## Archivos anteriores

`Services/Reports` conserva la construcción visual de tablas, gráficos, PDF e impresión. Los documentos reciben el nombre de empresa y datos preparados; los especializados consumen resultados de los servicios nuevos. Ya no dependen del prototipo. Los ViewModels actuales coordinan su consulta, construcción y salida, y las vistas llaman a sus comandos.

Los reportes de tabla se construyen con `TableReportDocument(empresa, titulo, periodo, columnas, filas)`. Los documentos especializados son `FinancialIndicatorsDocument(empresa, desde, hasta, indicadores)` y `FinancialPositionDocument(empresa, fechaCorte, resultado)`. El formato común incluye nombre de empresa, título, período, logotipo y numeración de páginas.

Para exportar: `PdfExportService.Generate(documento)` devuelve los bytes del PDF y `PdfExportService.Save(documento, ruta)` lo guarda mediante archivo temporal y sustitución del destino. La pantalla elige la ruta y comunica los errores. Para imprimir: `ReportPrintService.Print(documento)` muestra el diálogo de Windows y devuelve `false` si el usuario cancela. Los errores de archivo o impresora se propagan para que los trate la pantalla.

El PDF de indicadores muestra el valor del período consultado. En pantalla, AccountingViewModel consulta el mismo servicio por mes para construir la evolución con ScottPlot, según docs/vistas.md. Los gráficos de barras SVG continúan disponibles para los documentos que los necesiten. Los casos sin registros muestran un mensaje y los gráficos vacíos se omiten.

`OperationalDemoStore.cs` se retiró al adaptar las vistas al flujo persistente y comprobar que ya no tenía referencias. No se conservan datos ficticios en su lugar.

## Validación de esta etapa

Revisión estática de contratos y sintaxis C#, y revisión independiente de código. No se compiló ni ejecutó el proyecto por instrucción del usuario. Las pantallas y ViewModels ya están adaptados; la comprobación mediante compilación y ejecución queda para otra etapa.
