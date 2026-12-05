# Vistas conectadas a ViewModels

Las vistas usan los modelos, comandos y resultados actuales. Se conservan los recursos de color, tipografía, encabezados, tablas, tarjetas y diálogos del proyecto. El acceso de empleado y el reporte de ventas se comprobaron mediante ejecución y renderizado en diciembre de 2026.

## Arranque y sesión

`MainWindow` crea `ApplicationFactory`, que compone los servicios y los ViewModels sin contenedores adicionales. El acceso utiliza LoginViewModel: usuario y contraseña para gerencia o código para empleado. No hay credenciales de demostración.

Al autenticar, MainWindow transfiere la factory a ShellWindow. Se comparte un AppDbContext durante la sesión y las acciones de la interfaz se esperan y se serializan mediante IsBusy. El contexto se libera al cerrar ShellWindow; cerrar sesión abre un acceso nuevo con dependencias nuevas.

El acceso espera a que DatabaseInitializer aplique las migraciones y cargue configuración, administrador, cuentas y período. La base se ubicará en `%LOCALAPPDATA%\RocaMaya\RocaMaya.db`. Ver docs/inicializacion.md. Esta preparación aún no se ha ejecutado.

## Navegación

ShellWindow utiliza plantillas por tipo de ViewModel y ContentControl enlazado a CurrentViewModel. La barra lateral muestra Sections, conserva su paleta y selección y llama a NavigateAsync. Se mantienen la contracción animada, F11 para enfoque de caja y Esc para salir del enfoque.

Gerencia inicia en Ventas y no contiene Resumen ni Caja. Se eliminaron DashboardView y DashboardViewModel. El modo empleado conserva Caja, Clientes, Crédito e Inventario.

No se cambia de pantalla ni se cierra la sesión mientras una operación está en curso. Al salir del modo empleado, se consulta el estado de caja y, si está abierta, se solicita su conteo y cierre. Cancelar conserva la ventana y la sesión. Gerencia sale sin abrir el conteo ni operar la caja.

## Enlaces y eventos

- Las vistas reciben DataContext desde ShellWindow; no crean ViewModels ni acceden a servicios directamente.
- Los campos enlazan los nombres actuales de modelos y resultados. Las opciones usan enums y los permisos usan bool.
- Los eventos se limitan a seleccionar registros, esperar comandos o métodos del ViewModel y abrir/cerrar diálogos. Los servicios conservan las reglas y transacciones.
- Los formularios se deshabilitan durante IsBusy y muestran StatusMessage. Los campos numéricos usan validación de conversión; los diálogos de edición validan su BindingGroup antes de guardar.
- LastOperationSucceeded evita cerrar un diálogo de edición cuando el ViewModel comunicó un error.
- Los PasswordBox se leen en eventos simples, se pasan al ViewModel y se limpian. Los códigos de autorización se validan en el ViewModel, no en la ventana que los captura.
- El código y las fechas de productos inexistentes en el esquema anterior no se simulan. Las cantidades iniciales se registran mediante Compras, y los avisos ficticios de vencimientos se retiraron.

## Pantallas

Clientes, proveedores e inventario mantienen sus listas y paneles de detalle con diálogos sobre los mismos ViewModels. El modo empleado consulta sin editar catálogos. Las selecciones consultan detalles con await y respetan IsBusy.

El acceso de empleado muestra `EJM: 0000` cuando el campo está vacío y sin foco. El botón recibe el foco al completar la preparación de la base y al validar un intento vacío. El nombre de usuario de gerencia acepta espacios y símbolos tanto al crearlo como al iniciar sesión; se comprueban el campo vacío, la cuenta existente y la contraseña.

Caja es una pantalla de empleado. Las tarjetas muestran nombre, código y precio con Agregar. La cantidad se edita en el carrito y admite enteros positivos hasta las existencias cargadas; agregar de nuevo un producto incrementa su misma fila. Vaciar está a la derecha del título y solicita confirmación; la × a la derecha de cada producto lo elimina directamente. Elegir Crédito muestra inmediatamente el ComboBox de clientes y Crear cliente a su derecha. Este botón abre el formulario modal, guarda y selecciona el registro nuevo. El check Empresa / Persona jurídica usa los campos existentes: nombre o razón social, identidad o RTN y teléfono. Los nuevos créditos de Caja no tienen vencimiento ni intereses. El conteo de caja acepta fracciones y desplaza su lista de denominaciones. Las autorizaciones de apertura y abonos respetan las opciones configuradas.

El cobro en efectivo muestra total a pagar, cantidad recibida, cambio y Ajustar, sin logo ni teclado en pantalla. La cantidad se escribe con el teclado y admite enteros o decimales no negativos; las mismas restricciones se aplican al pegar. Se redondea a dos decimales y solo permite confirmar un importe suficiente, mediante Enter o clic. Ajustar coloca el total exacto y Cancelar cierra sin cobrar.

Compras conserva registro, compras recientes y reporte por proveedor. La entrada de cantidades, costo e impuesto genera filas de borrador; el servicio valida y registra la factura completa. El alta de productos navega a Inventario.

Créditos muestra deudas por cliente, abonos del crédito seleccionado y antigüedad. Ventas filtra por mes y año, lista aperturas a la izquierda y muestra las facturas de la sesión a la derecha. Cada factura contiene productos y cantidades agrupados, total y forma de pago; debajo se muestran fondo inicial, ventas en efectivo, inicial más efectivo y contado al cierre. Una caja abierta muestra «En curso» y conteo «Pendiente». El PDF y la impresión usan la consulta mostrada. Contabilidad utiliza los filtros y comandos genéricos de AccountingViewModel; el balance muestra solamente cuentas de activo, pasivo y patrimonio.

Configuración muestra datos de empresa, opciones de empleado y gestión de usuarios. El estado inicial se elige al crear; las cuentas existentes usan Activar/desactivar, conservando el bloqueo de la cuenta autenticada.

Los bloques históricos o vencimientos que el esquema y los resultados actuales no contienen se sustituyeron por valores reales disponibles. No se inventaron series para conservar gráficos antiguos.

El resumen contable recupera las pestañas de ratios con gráficos ScottPlot.WPF: línea azul con puntos, valores mensuales, explicación y referencias de liquidez corriente (1,5), prueba ácida (1) y endeudamiento (60 %), conservadas del diseño anterior. Se incluyen los siete ratios actuales, también rotación de inventario. Las referencias son líneas visuales, no validaciones del sistema.

AccountingViewModel consulta ObtenerIndicadoresAsync para el rango Desde–Hasta y para los seis meses terminados en Hasta. El último mes se consulta solo hasta ese día; los anteriores son meses completos. El encabezado y las tarjetas muestran el rango seleccionado; el gráfico identifica su ventana mensual aparte. Las consultas son secuenciales sobre el contexto compartido. Los resultados se publican juntos después de completar la carga; los valores no calculables permanecen nulos y se dibujan como huecos, sin sustituirlos por cero. Si todos son nulos se muestra un mensaje. AccountingView solo dibuja al cargar el control o cambiar su DataContext, sin consultar servicios ni mantener suscripciones adicionales.

Se retiraron Dapper y ClosedXML del proyecto por no tener usos. Se conserva ScottPlot.WPF para estos gráficos. No se compiló, ejecutó ni comprobó visualmente esta restauración; se revisaron sintaxis, XML, eventos y API de ScottPlot 5.1.59 mediante lectura.

Se eliminaron FiadoView y ClientesAbonosView, porque sus flujos están en Caja y Créditos. También se retiró OperationalDemoStore después de comprobar que no tenía referencias.

## Validación

Revisión estática de XML, recursos, namescopes, eventos y sintaxis C#, más revisión independiente de código. Sin compilación, ejecución, generación de PDF ni pruebas visuales de la aplicación.
