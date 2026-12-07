# Inicialización de la base de datos

Se prepararon los archivos fuente; no se compiló ni ejecutó la aplicación, EF, la carga inicial o las migraciones. No se creó el archivo SQLite durante esta tarea.

## Archivos y responsabilidades

| Archivo | Responsabilidad |
| --- | --- |
| Data/DatabaseInitializer.cs | Preparar el directorio, aplicar migraciones pendientes y llamar a la carga inicial. |
| Data/InitialDataLoader.cs | Registrar configuración, cuentas, administrador y período actual dentro de una transacción. |
| Data/DatabaseLocation.cs | Definir una única ubicación y conexión SQLite para aplicación y herramientas. |
| Data/Migrations/20261128000100_InitialCreate.cs | Crear las 17 tablas y sus relaciones e índices; permite revertir esta migración. |
| Data/Migrations/20261128000100_InitialCreate.Designer.cs | Conservar el modelo de destino congelado de la primera migración. |
| Data/Migrations/AppDbContextModelSnapshot.cs | Estado conocido del esquema para comparar cambios en migraciones futuras. |
| Factories/AppDbContextFactory.cs | Permitir que las herramientas de EF creen el contexto sin abrir la interfaz. |

La migración inicial y sus metadatos se prepararon manualmente como código fuente, ya que no se autorizó compilar ni ejecutar dotnet ef. El destino y snapshot son independientes del código vivo de AppDbContext. Su correspondencia con el esquema se revisó estáticamente; la validación con EF queda para la fase de compilación y pruebas.

## Datos iniciales para revisar

| Dato | Valor inicial |
| --- | --- |
| Nombre de usuario de gerencia | admin |
| Nombre visible | Administrador |
| Código de usuario | USR-ADMIN |
| Contraseña | La solicitada por el usuario, definida únicamente como entrada del hash en InitialDataLoader.cs |
| Usuario activo | Sí |
| Acceso de empleado | Código 0000 en configuración; no se crea un usuario Empleado |
| Autorización de operaciones | Código 1234 en configuración |
| Nombre de empresa | Consul Farma Roca Maya |
| RTN, teléfono y dirección | Vacíos para completar con datos reales |
| Porcentaje ISV | 0, valor provisional editable; no representa una determinación del tratamiento fiscal del negocio |
| Tipo de período contable | Mensual |
| Permitir empleado abrir caja sin autorización | No |
| Permitir empleado cobrar créditos sin autorización | No |
| Período inicial | Período calendario que contiene la fecha local de arranque |

Los tres secretos se convierten a hash PBKDF2 con sal aleatoria mediante SeguridadContrasena. La base solo almacena esos hashes. Usuario con contraseña corresponde al acceso de gerencia; el acceso compartido de empleado se valida contra Configuracion.CodigoAccesoEmpleadoHash. No hay tabla, enum o entidad de roles.

No se cargan clientes, proveedores, productos, dinero, deuda o transacciones ficticias. Los saldos iniciales deben representar valores reales del negocio y se registrarán por los flujos correspondientes.

## Catálogo inicial

El catálogo operativo tiene 13 cuentas activas de sistema, sin grupos. Cada cuenta recibe un código interno con prefijo `CTA`. La clave del plan contable conserva la clasificación. Sus prefijos 11 y 21 identifican activos y pasivos corrientes en los estados financieros y los indicadores.

| Clave del plan | Nombre | Tipo | Naturaleza |
| --- | --- | --- | --- |
| 1101 | Caja General | Activo | Deudora |
| 1102 | Cuentas por Cobrar | Activo | Deudora |
| 1106 | Intereses por Cobrar | Activo | Deudora |
| 1103 | Inventario | Activo | Deudora |
| 1104 | ISV Crédito Fiscal | Activo | Deudora |
| 2101 | Cuentas por Pagar | Pasivo | Acreedora |
| 2102 | ISV Débito Fiscal | Pasivo | Acreedora |
| 3101 | Capital Social | Patrimonio | Acreedora |
| 3104 | Utilidades Retenidas | Patrimonio | Acreedora |
| 4101 | Ventas | Ingreso | Acreedora |
| 4102 | Ingresos por Intereses | Ingreso | Acreedora |
| 5101 | Costo de Ventas | Costo | Deudora |
| 61 | Gastos Operativos | Gasto | Deudora |

Los asientos de compra, venta y abono mantienen sus códigos de registro. El Libro mayor lista las cuentas operativas con movimientos al corte y reúne los gastos operativos históricos bajo la cuenta 61. El diario y los estados financieros conservan el detalle de los asientos históricos, incluidas las cuentas anteriores sin equivalencia en el catálogo operativo. El Kardex sigue obteniendo las cantidades y los costos de las mismas líneas de factura que generan los movimientos contables de Inventario y Costo de Ventas.

Intereses por Cobrar admite asientos explícitos de devengo. Los abonos siguen aplicando las reglas de intereses del flujo de crédito existente.

## Qué pasa en cada arranque

1. MainWindow carga sin permitir el acceso mientras se inicializa.
2. DatabaseInitializer crea el directorio de datos y aplica las migraciones pendientes con MigrateAsync.
3. InitialDataLoader comienza una transacción.
4. Si falta la configuración, la crea con los valores anteriores. Si ya existe, la conserva completa.
5. Agrega las cuentas operativas faltantes y actualiza su configuración por código, conservando sus identificadores y los asientos vinculados.
6. Crea el administrador solo si la tabla Usuario está vacía. Renombrar un administrador existente no recrea otra cuenta con la contraseña inicial.
7. Si un período ya cubre la fecha, lo conserva incluso si está cerrado. Si falta, calcula el período según la configuración y lo agrega abierto, sin superponer fechas.
8. Confirma los datos y habilita el acceso. Si falla la carga, revierte la transacción y muestra un error con opción de reintentar.

Las migraciones se aplican antes de la transacción de datos iniciales. Si falla la carga de datos, un reintento reconoce la estructura ya creada y vuelve a intentar la carga. No se utiliza EnsureCreated, EnsureDeleted ni borrado de datos.

La base se ubica en `database/RocaMaya.db`, en la raíz del repositorio. La aplicación y las herramientas de EF buscan la solución desde la ubicación del ensamblado, por lo que no dependen del directorio de trabajo. Fuera del repositorio, utilizan la carpeta `database` junto a la aplicación. La factory de herramientas también prepara el directorio para permitir `database update` antes de abrir la aplicación.

El archivo `RocaMaya.db` se puede incluir en Git para compartir los datos de prueba. Los archivos temporales de SQLite (`-wal`, `-shm` y `-journal`) están excluidos. Antes de hacer commit de la base, cierra la aplicación para que SQLite termine de guardar los cambios en el archivo principal. Cada clon trabaja con su propia copia; los cambios de datos se comparten mediante commits y no se sincronizan automáticamente.

## Cómo cambiar el esquema después

Los cambios de estructura se hacen en los modelos y en el mapeo de AppDbContext, no en DatabaseInitializer ni en InitialDataLoader. Después se agrega una migración nueva. No se modifica una migración que ya se haya aplicado ni se mantiene el snapshot a mano para cambios futuros.

Cuando se autorice compilar y usar las herramientas de EF, el flujo será:

```powershell
dotnet ef migrations add NombreDelCambio --project SistemaRocaMaya --output-dir Data/Migrations
```

Se revisa la migración generada y la aplicación la aplicará en su siguiente inicialización. También puede aplicarse explícitamente con database update cuando se autorice. El comando anterior no se ejecutó durante esta tarea. El script database/esquema.sql queda como referencia del diseño inicial; el flujo de ejecución utiliza migraciones.

## Validación de la migración inicial

Se compararon las 17 tablas, los 135 campos, las 21 claves foráneas y los 21 índices con el esquema y el mapeo, incluida la unicidad de Credito.FacturaVentaID. Se verificó el orden de creación/eliminación, la igualdad del destino y el snapshot, la jerarquía de las 50 cuentas originales y la presencia de los nueve códigos automáticos. La revisión independiente encontró la preparación del directorio en la factory de herramientas y se corrigió. No se ejecutaron EF, SQLite, hashes, migraciones ni el proyecto durante esa revisión.
