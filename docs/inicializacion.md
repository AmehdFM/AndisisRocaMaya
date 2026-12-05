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

Se incluyen 50 cuentas entre grupos y cuentas de movimiento. Todas comienzan activas y marcadas como cuentas de sistema. Las cuentas padre se crean antes de sus hijas. Los códigos 11 y 21 conservan la clasificación de corriente que usan los indicadores.

| Código | Nombre | Tipo | Naturaleza | Padre |
| --- | --- | --- | --- | --- |
| 1 | Activos | Activo | Deudora | — |
| 11 | Activos corrientes | Activo | Deudora | 1 |
| 1101 | Caja | Activo | Deudora | 11 |
| 1102 | Cuentas por cobrar a clientes | Activo | Deudora | 11 |
| 1103 | Inventario de mercadería | Activo | Deudora | 11 |
| 1104 | ISV de compras | Activo | Deudora | 11 |
| 1105 | Pagos anticipados | Activo | Deudora | 11 |
| 12 | Activos no corrientes | Activo | Deudora | 1 |
| 1201 | Mobiliario y equipo | Activo | Deudora | 12 |
| 1202 | Equipo de cómputo | Activo | Deudora | 12 |
| 1203 | Depreciación acumulada | Activo | Acreedora | 12 |
| 2 | Pasivos | Pasivo | Acreedora | — |
| 21 | Pasivos corrientes | Pasivo | Acreedora | 2 |
| 2101 | Cuentas por pagar a proveedores | Pasivo | Acreedora | 21 |
| 2102 | ISV de ventas | Pasivo | Acreedora | 21 |
| 2103 | Otras cuentas por pagar | Pasivo | Acreedora | 21 |
| 22 | Pasivos no corrientes | Pasivo | Acreedora | 2 |
| 2201 | Préstamos a largo plazo | Pasivo | Acreedora | 22 |
| 3 | Patrimonio | Patrimonio | Acreedora | — |
| 31 | Patrimonio del propietario | Patrimonio | Acreedora | 3 |
| 3101 | Capital inicial | Patrimonio | Acreedora | 31 |
| 3102 | Aportaciones del propietario | Patrimonio | Acreedora | 31 |
| 3103 | Retiros del propietario | Patrimonio | Deudora | 31 |
| 3104 | Resultados acumulados | Patrimonio | Acreedora | 31 |
| 4 | Ingresos | Ingreso | Acreedora | — |
| 41 | Ingresos del negocio | Ingreso | Acreedora | 4 |
| 4101 | Ingresos por ventas | Ingreso | Acreedora | 41 |
| 4102 | Ingresos por intereses cobrados | Ingreso | Acreedora | 41 |
| 4103 | Ingresos por comisiones | Ingreso | Acreedora | 41 |
| 4104 | Otros ingresos | Ingreso | Acreedora | 41 |
| 4105 | Devoluciones y descuentos sobre ventas | Ingreso | Deudora | 41 |
| 5 | Costos | Costo | Deudora | — |
| 51 | Costo de la mercadería | Costo | Deudora | 5 |
| 5101 | Costo de ventas | Costo | Deudora | 51 |
| 6 | Gastos | Gasto | Deudora | — |
| 61 | Gastos operativos | Gasto | Deudora | 6 |
| 6101 | Alquiler | Gasto | Deudora | 61 |
| 6102 | Servicios públicos | Gasto | Deudora | 61 |
| 6103 | Sueldos y salarios | Gasto | Deudora | 61 |
| 6104 | Transporte y fletes | Gasto | Deudora | 61 |
| 6105 | Mantenimiento y reparaciones | Gasto | Deudora | 61 |
| 6106 | Papelería e insumos | Gasto | Deudora | 61 |
| 6107 | Depreciación | Gasto | Deudora | 61 |
| 6108 | Pérdidas y mermas de inventario | Gasto | Deudora | 61 |
| 6109 | Otros gastos operativos | Gasto | Deudora | 61 |
| 62 | Gastos financieros | Gasto | Deudora | 6 |
| 6201 | Intereses pagados | Gasto | Deudora | 62 |
| 6202 | Comisiones financieras | Gasto | Deudora | 62 |
| 63 | Impuestos y tasas | Gasto | Deudora | 6 |
| 6301 | Gastos por impuestos y tasas | Gasto | Deudora | 63 |

Los nueve códigos de asientos automáticos permanecen sin cambios: 1101, 1102, 1103, 1104, 2101, 2102, 4101, 4102 y 5101. El catálogo adicional prepara la clasificación de activos, patrimonio, ingresos y gastos; no agrega por sí mismo flujos de pagos a proveedores, depreciación automática, mermas o devengo de intereses.

## Qué pasa en cada arranque

1. MainWindow carga sin permitir el acceso mientras se inicializa.
2. DatabaseInitializer crea el directorio de datos y aplica las migraciones pendientes con MigrateAsync.
3. InitialDataLoader comienza una transacción.
4. Si falta la configuración, la crea con los valores anteriores. Si ya existe, la conserva completa.
5. Agrega únicamente cuentas cuyos códigos no existan; conserva nombres, estado y datos de cuentas existentes.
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

## Validación de esta entrega

Se compararon las 17 tablas, los 135 campos, las 21 claves foráneas y los 21 índices con el esquema y el mapeo, incluida la unicidad de Credito.FacturaVentaID. Se verificó el orden de creación/eliminación, la igualdad del destino y el snapshot, la jerarquía de las 50 cuentas y la presencia de los nueve códigos automáticos. La revisión independiente encontró la preparación del directorio en la factory de herramientas y se corrigió. No se ejecutaron EF, SQLite, hashes, migraciones ni el proyecto.
