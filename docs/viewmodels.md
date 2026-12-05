# ViewModels

Los ViewModels usan los modelos actuales y reciben las interfaces de servicios por constructor. No consultan AppDbContext, no mantienen un almacén global y no generan datos ficticios. Las vistas y la composición de dependencias ya están adaptadas.

## Convenciones

- `ViewModelBase` reúne notificaciones, `IsBusy`, `StatusMessage`, comprobación de gerencia, actualización de colecciones y salida PDF/impresión. `RunAsync` espera la operación y comunica errores; no ejecuta una segunda operación simultánea en el mismo ViewModel.
- CommunityToolkit.Mvvm genera las propiedades de campos con `ObservableProperty` y los comandos de métodos con `RelayCommand`. Por ejemplo, `LoadAsync` produce `LoadCommand`, `SaveAsync` produce `SaveCommand` y `CheckoutAsync` produce `CheckoutCommand`.
- No hay consultas en constructores ni tareas sin esperar en setters. La vista llama a `LoadCommand` al entrar y a los comandos de consulta al buscar o seleccionar registros.
- Las listas usan ObservableCollection. La edición de clientes, proveedores, productos y usuarios utiliza una copia, para evitar modificar un objeto rastreado antes de guardar.
- Los filtros enlazables a DatePicker usan DateTime; se convierten a DateOnly al llamar al servicio.
- Los campos de los modelos conservan sus nombres del esquema: `Nombre`, `ProductoID`, `Total`, etc. No se mantienen alias del modelo anterior.
- La vista debe bloquear los formularios mientras `IsBusy` sea verdadero. Las consultas de detalles además descartan resultados si cambió la selección durante la espera.

## Responsabilidades

| ViewModel | Función |
| --- | --- |
| LoginViewModel | Acceso de usuario o empleado; borra contraseñas y códigos después del intento. |
| ShellViewModel | Secciones permitidas, ViewModel activo, carga al navegar, barra lateral, enfoque de caja y cierre de sesión. |
| CustomersViewModel | Buscar, preparar formulario, crear y editar clientes. |
| SuppliersViewModel | Buscar, crear y editar proveedores; consultar sus compras. |
| InventoryViewModel | Buscar, crear y editar productos; consultar entradas y Kardex; exportar e imprimir Kardex. |
| PosViewModel | Preparar carrito, elegir contado o crédito, recibir efectivo, mostrar cambio y llamar al servicio de ventas; abrir y cerrar caja. |
| PurchasesViewModel | Preparar detalles y factura, registrar compra y consultar/exportar/imprimir historial por proveedor. |
| CreditsViewModel | Consultar créditos por cliente y abonos por crédito, registrar abonos y consultar/exportar/imprimir antigüedad de saldos. |
| SalesViewModel | Filtrar aperturas por mes y año; mostrar facturas con productos, cantidades, pago y cuatro importes; exportar e imprimir la consulta mostrada. |
| AccountingViewModel | Consultar indicadores, diario, mayor y estados financieros; exportar o imprimir la sección seleccionada. |
| SettingsViewModel | Configuración de empresa, usuarios, contraseñas y códigos de autorización mediante servicios. |

`CartItemViewModel` notifica cambios de cantidad y total de la fila; PosViewModel valida cantidades positivas y existencias. `PurchaseEntryViewModel` conserva las filas de compras. Los servicios validan y recalculan los importes persistidos.

FiadoViewModel y ClientesAbonosViewModel se eliminaron: el crédito de una venta se prepara en PosViewModel y los abonos se registran en CreditsViewModel. Ninguno conserva clientes o saldos paralelos.

## Navegación y permisos

ShellViewModel expone `Sections` y `CurrentViewModel`. La vista deberá usar un contenido enlazado al ViewModel activo, con plantillas para cada pantalla, en lugar de mantener un conjunto de propiedades Visibility. La sección Kardex PEPS utiliza InventoryViewModel.

Las secciones de gerencia requieren un usuario activo autenticado. Gerencia inicia en Ventas; Resumen se eliminó y Caja queda solo en el modo empleado. El modo empleado conserva Caja, Clientes, Crédito e Inventario y puede crear clientes desde Caja; la edición de clientes existentes y las demás modificaciones de catálogos requieren gerencia. La apertura de caja y el registro de abonos respetan las opciones de configuración o solicitan un código de autorización. Una venta a crédito de empleado requiere autorización por operación.

No se permite cambiar el estado de la cuenta con sesión abierta. Para cerrar sesión debe haber terminado la operación de la pantalla. El empleado debe cerrar la caja; gerencia puede salir sin operar una caja abierta. El formulario y los ViewModels pertenecen a la sesión: al iniciar otra sesión se crean instancias nuevas.

## Reportes

El comando consulta los datos, construye el documento y solicita guardar o imprimir. El diálogo de guardado está en ViewModelBase; PdfExportService recibe el documento y la ruta. Los errores de archivos o impresora se muestran mediante StatusMessage.

AccountingViewModel tiene un único `ExportCommand` y un único `PrintCommand` que operan sobre `SelectedSection`. Inventario, compras, créditos y ventas tienen comandos específicos para sus reportes. Ventas exporta la sesión y las facturas mostradas para que coincidan con sus cuatro importes; los demás reportes vuelven a consultar sus datos al exportar.

Las ventas al contado se asocian por MovimientoCaja y las de crédito por la secuencia de aperturas: VentaService exige una caja abierta al registrar cualquier factura. Esto contempla sesiones de varios días sin añadir una fecha de cierre ni cambiar el esquema. Las cantidades divididas por PEPS se agrupan por factura y producto.

Los créditos nuevos de Caja se registran sin vencimiento y con interés cero. Admiten abonos y aparecen como vigentes, sin días de mora, en antigüedad de saldos. Los créditos que ya tienen fecha mantienen su clasificación por vencimiento.

## Integración con vistas

La adaptación descrita a continuación ya está implementada en las vistas. Ver docs/vistas.md para composición, ciclo de sesión y validación estática. La preparación inicial de la base está implementada según docs/inicializacion.md. Las comprobaciones de compilación y ejecución quedan para otra etapa.

- Componer servicios y ViewModels con sus dependencias y el alcance correcto de AppDbContext. Los servicios de una operación comparten contexto y transacción; no se usa un contexto singleton ni se consulta en paralelo sobre él.
- Crear/adaptar el flujo de acceso para usar LoginViewModel y abrir ShellViewModel después de autenticar.
- Sustituir los constructores sin parámetros y referencias a SettingsViewModel.Instance en el code-behind.
- Adaptar bindings a los nombres de los modelos nuevos, enums y colecciones; enlazar comandos de selección y carga de detalles.
- Cambiar la navegación visual a CurrentViewModel y retirar las vistas de fiado/abonos duplicadas.
- Adaptar los diálogos de clientes, productos, proveedores, efectivo y autorización al estado de los ViewModels; no llamar a OperationalDemoStore.
- Sustituir los indicadores de vencimiento de productos: el esquema actual no tiene fecha de vencimiento de inventario. No se conservaron avisos ficticios.

La refactorización inicial de ViewModels se hizo sin cambiar las vistas; la siguiente etapa adaptó XAML, code-behind y arranque según la lista anterior. Se revisaron estáticamente sintaxis, nombres de contratos y comandos generados, con revisión independiente. No se compiló ni ejecutó el proyecto.
