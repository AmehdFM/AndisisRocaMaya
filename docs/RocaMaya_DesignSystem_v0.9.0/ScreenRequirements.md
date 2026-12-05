# Roca Maya — Requisitos de pantallas y salidas

**Fuente:** auditoría visual adjunta, revisión `f258cfc797f1a700b6c787b0e32918b12fd29c57` de `AmehdFM/AndisisRocaMaya`. 20 vistas, 1235 objetos declarados según el documento. Inventario estático, no una captura de ejecución. Las fichas siguientes extraen controles y propiedades declaradas; antes de migrar, verificar contra la rama actual y completar requisitos que no estén explícitos en XAML. No interpretar un campo sin nombre como inexistente.

## Ficha a completar por vista
- Identificador y archivo; módulo; permisos; plantilla aplicable.
- Controles, entradas, bindings, eventos, comandos, validaciones, dependencias y navegación.
- Filtros obligatorios y opcionales, alcance aplicado, columnas y totales.
- Logotipo y encabezado; exportación, impresión y formatos.
- Comportamiento anterior, propuesta, captura antes/después, resultados de pruebas y estado.
- Campos no aplicables justificados; registrar diferencias y bloqueos.


## Inicio de sesión — `MainWindow`
Login; conservar variantes de acceso y preparación.

Fuente: [Views/MainWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/MainWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 124 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 129 | FieldFeedback | — | — |
| 132 | TextBox | UsernameBox | Name=UsernameBox; Text={Binding Username, UpdateSourceTrigger=PropertyChanged}; PreviewKeyDown=UsernameBox_PreviewKeyDown; TextChanged=UsernameBox_TextChanged |
| 138 | FieldFeedback | EmployeeCodeFeedback | Name=EmployeeCodeFeedback |
| 142 | TextBox | EmployeeCodeInput | Name=EmployeeCodeInput; TextChanged=EmployeeCodeInput_TextChanged |
| 149 | FieldFeedback | — | — |
| 152 | PasswordBox | PasswordInput | Name=PasswordInput; PasswordChanged=ManagerPassword_Changed |
| 154 | TextBox | VisiblePasswordInput | Name=VisiblePasswordInput; Visibility=Collapsed; TextChanged=ManagerPassword_Changed |
| 159 | Button | PasswordVisibilityButton | Name=PasswordVisibilityButton; Click=TogglePasswordVisibility_Click; ToolTip=Mostrar contraseña |
| 170 | Button | Iniciar sesión | Content=Iniciar sesión; IsDefault=True; IsEnabled={Binding IsDatabaseReady}; Click=SignIn_Click |
| 180 | Button | Reintentar preparación | Content=Reintentar preparación; Click=InitializeDatabase_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Navegación y contenedor central — `ShellWindow`
Shell; conservar NavigationList, cierre de sesión y permisos.

Fuente: [Views/ShellWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/ShellWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 58 | Button | ☰ | Content=☰; Click=ToggleSidebar_Click; ToolTip=Contraer o desplegar la barra lateral |
| 63 | ListBox | NavigationList | Name=NavigationList; ItemsSource={Binding Sections}; SelectedItem={Binding CurrentSectionTitle, Mode=OneWay}; SelectionChanged=Navigation_SelectionChanged |
| 97 | Button | ↪  Cerrar sesión | Content=↪  Cerrar sesión; Click=SignOut_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Resumen — `DashboardView`
Panel gerencial; no inventar nuevas métricas.

Fuente: [Views/DashboardView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/DashboardView.xaml)

**Controles relevantes declarados:**

No se identificaron controles de este subconjunto; revisar el inventario completo adjunto.
**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Caja y punto de venta — `PosView`
Operación de caja/POS; preservar F11/Esc, apertura, impuestos, búsqueda, pagos y cálculo de cobro.

Fuente: [Views/PosView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/PosView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 50 | Button | {Binding CashActionLabel} | Content={Binding CashActionLabel}; Click=ToggleCashSession_Click |
| 54 | Button | Enfoque (F11 / Esc) | Command={Binding DataContext.ToggleFocusCommand, RelativeSource={RelativeSource AncestorType=Window}}; Content=Enfoque (F11 / Esc) |
| 55 | Image | — | Source={StaticResource ReportWordmark} |
| 77 | TextBox | ProductSearchBox | Name=ProductSearchBox; Text={Binding SearchText, UpdateSourceTrigger=PropertyChanged} |
| 94 | Button | Buscar | Content=Buscar; Command={Binding SearchCommand} |
| 96 | TextBox | {Binding LineTax, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding LineTax, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 126 | TextBox | 1 | Text=1 |
| 128 | Button | Agregar | Content=Agregar; Click=AddProduct_Click; Tag={Binding} |
| 148 | Button | Vaciar | Content=Vaciar; Command={Binding ClearCartCommand} |
| 172 | Button | × | Content=×; Command={Binding DataContext.RemoveCartItemCommand, RelativeSource={RelativeSource AncestorType=ItemsControl}}; CommandParameter={Binding} |
| 197 | ComboBox | {Binding PaymentMethods} | ItemsSource={Binding PaymentMethods}; SelectedItem={Binding SelectedPaymentMethod} |
| 206 | Button | — | Click=ChooseCustomer_Click |
| 216 | DatePicker | — | SelectedDate={Binding CreditDueDate} |
| 218 | TextBox | {Binding InterestRate, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding InterestRate, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 222 | Button | Cobrar | Content=Cobrar; IsEnabled={Binding IsCashOpen}; Click=Checkout_Click |
| 243 | Button | Abrir caja | Content=Abrir caja; Click=ToggleCashSession_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Ventas — `SalesView`
Consulta; preservar sesiones, ventas y detalles.

Fuente: [Views/SalesView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/SalesView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 20 | Image | — | Source={StaticResource ReportWordmark} |
| 32 | DatePicker | — | SelectedDate={Binding SessionStartDate, UpdateSourceTrigger=PropertyChanged} |
| 34 | DatePicker | — | SelectedDate={Binding SessionEndDate, UpdateSourceTrigger=PropertyChanged} |
| 35 | Button | Consultar | Content=Consultar; Command={Binding LoadCommand} |
| 37 | Button | Exportar PDF | Content=Exportar PDF; Command={Binding ExportCashReportCommand} |
| 38 | Button | Imprimir | Content=Imprimir; Command={Binding PrintCashReportCommand} |
| 50 | DataGrid | {Binding CashSessions} | ItemsSource={Binding CashSessions}; SelectedItem={Binding SelectedSession}; SelectionChanged=Session_SelectionChanged; IsReadOnly=True; CanUserAddRows=False |
| 52 | DataGridTextColumn | FECHA | Header=FECHA; Binding={Binding Fecha, StringFormat=dd/MM/yyyy} |
| 53 | DataGridTextColumn | APERTURA | Header=APERTURA; Binding={Binding HoraApertura, StringFormat=HH:mm} |
| 54 | DataGridTextColumn | CIERRE | Header=CIERRE; Binding={Binding HoraCierre, StringFormat=HH:mm} |
| 55 | DataGridTextColumn | ESPERADO | Header=ESPERADO; Binding={Binding MontoEsperado, StringFormat='L {0:N2}'} |
| 56 | DataGridTextColumn | CONTADO | Header=CONTADO; Binding={Binding MontoRealContado, StringFormat='L {0:N2}'} |
| 57 | DataGridTextColumn | DIFERENCIA | Header=DIFERENCIA; Binding={Binding Diferencia, StringFormat='L {0:N2}'} |
| 75 | DataGrid | {Binding SelectedCashSales} | ItemsSource={Binding SelectedCashSales}; SelectedItem={Binding SelectedSale}; SelectionChanged=Sale_SelectionChanged; IsReadOnly=True; CanUserAddRows=False |
| 77 | DataGridTextColumn | TICKET | Header=TICKET; Binding={Binding FacturaVentaCodigo} |
| 78 | DataGridTextColumn | FECHA Y HORA | Header=FECHA Y HORA; Binding={Binding Fecha, StringFormat=dd/MM/yyyy HH:mm} |
| 79 | DataGridTextColumn | CLIENTE ID | Header=CLIENTE ID; Binding={Binding ClienteID} |
| 80 | DataGridTextColumn | IMPUESTO | Header=IMPUESTO; Binding={Binding Impuesto, StringFormat='L {0:N2}'} |
| 81 | DataGridTextColumn | TOTAL EFECTIVO | Header=TOTAL EFECTIVO; Binding={Binding Total, StringFormat='L {0:N2}'} |
| 85 | DataGrid | {Binding SelectedSaleDetails} | ItemsSource={Binding SelectedSaleDetails}; IsReadOnly=True; CanUserAddRows=False |
| 87 | DataGridTextColumn | PRODUCTO ID | Header=PRODUCTO ID; Binding={Binding ProductoID} |
| 88 | DataGridTextColumn | CANTIDAD | Header=CANTIDAD; Binding={Binding Cantidad} |
| 89 | DataGridTextColumn | PRECIO | Header=PRECIO; Binding={Binding PrecioUnitario, StringFormat='L {0:N2}'} |
| 90 | DataGridTextColumn | SUBTOTAL | Header=SUBTOTAL; Binding={Binding Subtotal, StringFormat='L {0:N2}'} |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Clientes — `CustomersView`
Catálogo/mantenimiento.

Fuente: [Views/CustomersView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/CustomersView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 16 | Image | — | Source={StaticResource ReportWordmark} |
| 17 | Button | Crear cliente | Visibility={Binding IsManager, Converter={StaticResource BoolVisibility}}; Content=Crear cliente; Click=CreateCustomer_Click |
| 26 | TextBox | {Binding SearchText, UpdateSourceTrigger=PropertyChanged} | Text={Binding SearchText, UpdateSourceTrigger=PropertyChanged}; ToolTip=Buscar por nombre, teléfono o identidad/RTN (Enter) |
| 67 | Button | Ver | Content=Ver; Tag={Binding}; Click=ViewCustomer_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Crédito y Antigüedad de saldos — `CreditsView`
Consulta/operación de crédito; conservar ambas pestañas.

Fuente: [Views/CreditsView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/CreditsView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 16 | Image | — | Source={StaticResource ReportWordmark} |
| 32 | TabItem | Clientes y movimientos | Header=Clientes y movimientos |
| 55 | Button | Buscar | Content=Buscar; Command={Binding SearchCommand} |
| 56 | TextBox | {Binding SearchText, UpdateSourceTrigger=PropertyChanged} | Text={Binding SearchText, UpdateSourceTrigger=PropertyChanged}; ToolTip=Buscar por nombre, teléfono o identidad/RTN |
| 83 | ListBox | {Binding CustomersWithCredit} | ItemsSource={Binding CustomersWithCredit}; SelectedItem={Binding SelectedCustomer}; SelectionChanged=Customer_SelectionChanged |
| 152 | Button | ← Clientes | Content=← Clientes; Click=ShowCustomers_Click |
| 169 | Button | ＋  Registrar abono | Content=＋  Registrar abono; Click=RecordPayment_Click |
| 178 | DataGrid | {Binding CustomerCredits} | ItemsSource={Binding CustomerCredits}; SelectedItem={Binding SelectedCredit}; SelectionChanged=Credit_SelectionChanged; IsReadOnly=True; CanUserAddRows=False |
| 180 | DataGridTextColumn | CRÉDITO | Header=CRÉDITO; Binding={Binding CreditoCodigo} |
| 181 | DataGridTextColumn | INICIO | Header=INICIO; Binding={Binding FechaInicio, StringFormat={}{0:dd/MM/yyyy}} |
| 182 | DataGridTextColumn | VENCIMIENTO | Header=VENCIMIENTO; Binding={Binding FechaVencimiento, StringFormat={}{0:dd/MM/yyyy}} |
| 183 | DataGridTextColumn | ESTADO | Header=ESTADO; Binding={Binding Estado, Converter={StaticResource EnumLabel}} |
| 184 | DataGridTextColumn | CAPITAL PENDIENTE | Header=CAPITAL PENDIENTE; Binding={Binding SaldoCapital, StringFormat='L {0:N2}'} |
| 185 | DataGridTextColumn | INTERÉS PENDIENTE | Header=INTERÉS PENDIENTE; Binding={Binding SaldoInteres, StringFormat='L {0:N2}'} |
| 189 | DataGrid | {Binding SelectedCreditPayments} | ItemsSource={Binding SelectedCreditPayments}; IsReadOnly=True; CanUserAddRows=False |
| 191 | DataGridTextColumn | FECHA | Header=FECHA; Binding={Binding Fecha, StringFormat={}{0:dd/MM/yyyy HH:mm}} |
| 192 | DataGridTextColumn | MONTO | Header=MONTO; Binding={Binding MontoTotal, StringFormat='L {0:N2}'} |
| 193 | DataGridTextColumn | CAPITAL | Header=CAPITAL; Binding={Binding AbonoCapital, StringFormat='L {0:N2}'} |
| 194 | DataGridTextColumn | INTERÉS | Header=INTERÉS; Binding={Binding AbonoInteres, StringFormat='L {0:N2}'} |
| 201 | TabItem | Antigüedad de saldos | Header=Antigüedad de saldos; Visibility={Binding IsManager, Converter={StaticResource BoolVisibility}} |
| 206 | DatePicker | — | SelectedDate={Binding AgingAsOfDate} |
| 207 | TextBox | {Binding AgingSearchText, UpdateSourceTrigger=PropertyChanged} | Text={Binding AgingSearchText, UpdateSourceTrigger=PropertyChanged}; ToolTip=Buscar por cliente |
| 208 | Button | Actualizar | Content=Actualizar; Command={Binding LoadAgingCommand} |
| 209 | Button | Exportar PDF | Content=Exportar PDF; Command={Binding ExportAgingReportCommand} |
| 210 | Button | Imprimir | Content=Imprimir; Command={Binding PrintAgingReportCommand} |
| 212 | DataGrid | {Binding AgingCustomers} | ItemsSource={Binding AgingCustomers}; IsReadOnly=True; CanUserAddRows=False |
| 214 | DataGridTextColumn | CLIENTE | Header=CLIENTE; Binding={Binding ClienteNombre} |
| 215 | DataGridTextColumn | VENCIMIENTO | Header=VENCIMIENTO; Binding={Binding FechaVencimiento, StringFormat={}{0:dd/MM/yyyy}} |
| 216 | DataGridTextColumn | DÍAS MORA | Header=DÍAS MORA; Binding={Binding DiasMora} |
| 217 | DataGridTextColumn | SALDO | Header=SALDO; Binding={Binding Saldo, StringFormat='L {0:N2}'} |
| 218 | DataGridTextColumn | VIGENTE | Header=VIGENTE; Binding={Binding Vigente, StringFormat='L {0:N2}'} |
| 219 | DataGridTextColumn | 1–30 DÍAS | Header=1–30 DÍAS; Binding={Binding Mora1A30, StringFormat='L {0:N2}'} |
| 220 | DataGridTextColumn | 31–60 DÍAS | Header=31–60 DÍAS; Binding={Binding Mora31A60, StringFormat='L {0:N2}'} |
| 221 | DataGridTextColumn | 61–90 DÍAS | Header=61–90 DÍAS; Binding={Binding Mora61A90, StringFormat='L {0:N2}'} |
| 222 | DataGridTextColumn | MÁS DE 90 | Header=MÁS DE 90; Binding={Binding MoraMayor90, StringFormat='L {0:N2}'} |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Compras e Historial por proveedor — `PurchasesView`
Operación y consulta; conservar ambas pestañas, ISV por línea, costo, cantidad y filtros.

Fuente: [Views/PurchasesView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/PurchasesView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 25 | Image | — | Source={StaticResource ReportWordmark} |
| 28 | Button | Inventario | Content=Inventario; Command={Binding DataContext.NavigateCommand, RelativeSource={RelativeSource AncestorType=Window}}; CommandParameter=Inventario; IsEnabled={Binding IsBusy, Converter={StaticResource NotBusy}} |
| 37 | TabItem | Registrar compra | Header=Registrar compra |
| 63 | ComboBox | {Binding Suppliers} | ItemsSource={Binding Suppliers}; SelectedItem={Binding SelectedSupplier}; DisplayMemberPath=Nombre |
| 67 | DatePicker | — | SelectedDate={Binding PurchaseDate} |
| 71 | ComboBox | {Binding PaymentMethods} | ItemsSource={Binding PaymentMethods}; SelectedItem={Binding SelectedPaymentMethod} |
| 81 | Button | Buscar | Content=Buscar; Command={Binding SearchProductsCommand} |
| 85 | TextBox | {Binding ProductSearchText, UpdateSourceTrigger=PropertyChanged} | Text={Binding ProductSearchText, UpdateSourceTrigger=PropertyChanged}; ToolTip=Buscar productos por nombre o código |
| 91 | DataGrid | {Binding Products} | ItemsSource={Binding Products}; SelectedItem={Binding SelectedProduct}; IsReadOnly=True; CanUserAddRows=False |
| 93 | DataGridTextColumn | PRODUCTO | Header=PRODUCTO; Binding={Binding Nombre} |
| 94 | DataGridTextColumn | CÓDIGO | Header=CÓDIGO; Binding={Binding ProductoCodigo} |
| 95 | DataGridTextColumn | EXISTENCIA | Header=EXISTENCIA; Binding={Binding Cantidad} |
| 96 | DataGridTextColumn | COSTO ACTUAL | Header=COSTO ACTUAL; Binding={Binding Costo, StringFormat='L {0:N2}'} |
| 108 | TextBox | QuantityInput | Name=QuantityInput; Text={Binding Quantity, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 112 | TextBox | UnitCostInput | Name=UnitCostInput; Text={Binding UnitCost, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 116 | TextBox | LineTaxInput | Name=LineTaxInput; Text={Binding LineTax, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 118 | Button | Agregar | Content=Agregar; Command={Binding AddProductCommand} |
| 139 | DataGrid | {Binding ProductRows} | ItemsSource={Binding ProductRows}; IsReadOnly=True; CanUserAddRows=False |
| 141 | DataGridTextColumn | PRODUCTO | Header=PRODUCTO; Binding={Binding Name} |
| 142 | DataGridTextColumn | CANTIDAD | Header=CANTIDAD; Binding={Binding Quantity} |
| 143 | DataGridTextColumn | COSTO UNIT. | Header=COSTO UNIT.; Binding={Binding UnitCost, StringFormat='L {0:N2}'} |
| 144 | DataGridTextColumn | IMPUESTO | Header=IMPUESTO; Binding={Binding Tax, StringFormat='L {0:N2}'} |
| 145 | DataGridTextColumn | TOTAL | Header=TOTAL; Binding={Binding LineTotal, StringFormat='L {0:N2}'} |
| 146 | DataGridTemplateColumn | — | Header= |
| 151 | Button | Quitar | Content=Quitar; Command={Binding DataContext.RemoveProductCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}; CommandParameter={Binding} |
| 161 | Button | Registrar compra | Content=Registrar compra; Command={Binding RegisterPurchaseCommand} |
| 181 | Button | Actualizar | Content=Actualizar; Command={Binding SearchPurchasesCommand} |
| 208 | TabItem | Historial de compras por proveedor | Header=Historial de compras por proveedor |
| 217 | DatePicker | — | SelectedDate={Binding ReportStartDate} |
| 219 | DatePicker | — | SelectedDate={Binding ReportEndDate} |
| 222 | ComboBox | {Binding Suppliers} | ItemsSource={Binding Suppliers}; SelectedItem={Binding SelectedReportSupplier}; DisplayMemberPath=Nombre; ToolTip=Seleccionar proveedor |
| 224 | TextBox | {Binding ReportProductSearchText, UpdateSourceTrigger=PropertyChanged} | Text={Binding ReportProductSearchText, UpdateSourceTrigger=PropertyChanged}; ToolTip=Buscar por nombre de producto |
| 225 | Button | Consultar | Content=Consultar; Command={Binding LoadReportCommand} |
| 226 | Button | Exportar PDF | Content=Exportar PDF; Command={Binding ExportPurchaseReportCommand} |
| 227 | Button | Imprimir | Content=Imprimir; Command={Binding PrintPurchaseReportCommand} |
| 236 | DataGrid | {Binding PurchaseCostRows} | ItemsSource={Binding PurchaseCostRows}; IsReadOnly=True; CanUserAddRows=False |
| 238 | DataGridTextColumn | FECHA | Header=FECHA; Binding={Binding Fecha, StringFormat='{}{0:dd/MM/yyyy}'} |
| 239 | DataGridTextColumn | COMPRA | Header=COMPRA; Binding={Binding FacturaCodigo} |
| 240 | DataGridTextColumn | PRODUCTO | Header=PRODUCTO; Binding={Binding ProductoNombre} |
| 241 | DataGridTextColumn | CANTIDAD | Header=CANTIDAD; Binding={Binding Cantidad} |
| 242 | DataGridTextColumn | COSTO UNITARIO | Header=COSTO UNITARIO; Binding={Binding CostoUnitario, StringFormat='L {0:N2}'} |
| 243 | DataGridTextColumn | COSTO ANTERIOR | Header=COSTO ANTERIOR; Binding={Binding CostoAnterior, StringFormat='L {0:N2}', TargetNullValue='Sin compra anterior'} |
| 244 | DataGridTextColumn | VARIACIÓN % | Header=VARIACIÓN %; Binding={Binding VariacionPorcentual, StringFormat='{}{0:N2} %', TargetNullValue='Sin dato'} |
| 245 | DataGridTextColumn | TOTAL DE LÍNEA | Header=TOTAL DE LÍNEA; Binding={Binding Total, StringFormat='L {0:N2}'} |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Proveedores — `SuppliersView`
Catálogo/mantenimiento y consulta.

Fuente: [Views/SuppliersView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/SuppliersView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 10 | Button | ＋  Nuevo proveedor | Visibility={Binding IsManager, Converter={StaticResource BoolVisibility}}; Content=＋  Nuevo proveedor; Click=CreateSupplier_Click |
| 17 | TextBox | {Binding SearchText, UpdateSourceTrigger=PropertyChanged} | Text={Binding SearchText, UpdateSourceTrigger=PropertyChanged}; ToolTip=Buscar proveedor por nombre, teléfono o correo (Enter) |
| 21 | ListBox | {Binding Suppliers} | ItemsSource={Binding Suppliers}; SelectedItem={Binding SelectedSupplier}; SelectionChanged=Supplier_SelectionChanged |
| 56 | Button | Editar proveedor | Visibility={Binding IsManager, Converter={StaticResource BoolVisibility}}; Content=Editar proveedor; Click=EditSupplier_Click |
| 67 | DatePicker | — | SelectedDate={Binding StartDate}; ToolTip=Desde |
| 68 | DatePicker | — | SelectedDate={Binding EndDate}; ToolTip=Hasta |
| 69 | Button | Consultar | Content=Consultar; Command={Binding LoadPurchasesCommand} |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Inventario y Kardex PEPS — `InventoryView`
Catálogo y Kardex PEPS; conservar lógica PEPS.

Fuente: [Views/InventoryView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/InventoryView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 11 | Image | — | Source={StaticResource ReportWordmark} |
| 12 | Button | Crear producto | Visibility={Binding IsManager, Converter={StaticResource BoolVisibility}}; Content=Crear producto; Click=CreateProduct_Click |
| 22 | TextBox | {Binding SearchText, UpdateSourceTrigger=PropertyChanged} | Text={Binding SearchText, UpdateSourceTrigger=PropertyChanged}; ToolTip=Buscar por nombre o código (Enter) |
| 26 | ListBox | {Binding Products} | ItemsSource={Binding Products}; SelectedItem={Binding SelectedProduct}; SelectionChanged=Product_SelectionChanged |
| 71 | Button | Editar | Content=Editar; Click=EditProduct_Click; Visibility={Binding IsManager, Converter={StaticResource BoolVisibility}} |
| 78 | DatePicker | — | SelectedDate={Binding StartDate}; ToolTip=Desde |
| 79 | DatePicker | — | SelectedDate={Binding EndDate}; ToolTip=Hasta |
| 80 | Button | Consultar | Content=Consultar; Command={Binding LoadHistoryCommand} |
| 81 | Button | Exportar PDF | Content=Exportar PDF; Command={Binding ExportKardexCommand} |
| 82 | Button | Imprimir | Content=Imprimir; Command={Binding PrintKardexCommand} |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Contabilidad e indicadores — `AccountingView`
Reportes contables; preservar orden, períodos, cuentas, débitos/créditos y totales.

Fuente: [Views/AccountingView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/AccountingView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 56 | DatePicker | — | SelectedDate={Binding StartDate} |
| 58 | DatePicker | — | SelectedDate={Binding EndDate} |
| 61 | DatePicker | — | SelectedDate={Binding CutoffDate} |
| 63 | Button | Actualizar | Content=Actualizar; Command={Binding RefreshCommand} |
| 64 | Button | Exportar PDF | Content=Exportar PDF; Command={Binding ExportCommand} |
| 65 | Button | Imprimir | Content=Imprimir; Command={Binding PrintCommand} |
| 133 | DataGrid | {Binding JournalEntries} | ItemsSource={Binding JournalEntries}; Visibility={Binding SelectedSection, Converter={StaticResource SectionVisibility}, ConverterParameter='Libro diario'} |
| 135 | DataGridTextColumn | FECHA | Header=FECHA; Binding={Binding Fecha, StringFormat={}{0:dd/MM/yyyy}} |
| 136 | DataGridTextColumn | ASIENTO | Header=ASIENTO; Binding={Binding Codigo} |
| 137 | DataGridTextColumn | DESCRIPCIÓN | Header=DESCRIPCIÓN; Binding={Binding Descripcion} |
| 138 | DataGridTextColumn | CÓDIGO | Header=CÓDIGO; Binding={Binding CuentaCodigo} |
| 139 | DataGridTextColumn | CUENTA | Header=CUENTA; Binding={Binding CuentaNombre} |
| 140 | DataGridTextColumn | DEBE | Header=DEBE; Binding={Binding Debe, StringFormat='L {0:N2}'} |
| 141 | DataGridTextColumn | HABER | Header=HABER; Binding={Binding Haber, StringFormat='L {0:N2}'} |
| 149 | ListBox | {Binding LedgerAccounts} | ItemsSource={Binding LedgerAccounts}; SelectedItem={Binding SelectedAccount} |
| 159 | DataGrid | {Binding LedgerEntries} | ItemsSource={Binding LedgerEntries} |
| 161 | DataGridTextColumn | FECHA | Header=FECHA; Binding={Binding Fecha, StringFormat={}{0:dd/MM/yyyy}} |
| 162 | DataGridTextColumn | ASIENTO | Header=ASIENTO; Binding={Binding Codigo} |
| 163 | DataGridTextColumn | DESCRIPCIÓN | Header=DESCRIPCIÓN; Binding={Binding Descripcion} |
| 164 | DataGridTextColumn | DEBE | Header=DEBE; Binding={Binding Debe, StringFormat='L {0:N2}'} |
| 165 | DataGridTextColumn | HABER | Header=HABER; Binding={Binding Haber, StringFormat='L {0:N2}'} |
| 166 | DataGridTextColumn | SALDO | Header=SALDO; Binding={Binding Saldo, StringFormat='L {0:N2}'} |
| 192 | DataGrid | {Binding IncomeStatement.Cuentas} | ItemsSource={Binding IncomeStatement.Cuentas} |
| 194 | DataGridTextColumn | GRUPO | Header=GRUPO; Binding={Binding TipoCuenta, Converter={StaticResource EnumLabel}} |
| 195 | DataGridTextColumn | CÓDIGO | Header=CÓDIGO; Binding={Binding Codigo} |
| 196 | DataGridTextColumn | CUENTA | Header=CUENTA; Binding={Binding Nombre} |
| 197 | DataGridTextColumn | DEBE | Header=DEBE; Binding={Binding Debe, StringFormat='L {0:N2}'} |
| 198 | DataGridTextColumn | HABER | Header=HABER; Binding={Binding Haber, StringFormat='L {0:N2}'} |
| 199 | DataGridTextColumn | SALDO | Header=SALDO; Binding={Binding Saldo, StringFormat='L {0:N2}'} |
| 230 | DataGrid | {Binding FinancialPositionAccounts} | ItemsSource={Binding FinancialPositionAccounts} |
| 232 | DataGridTextColumn | GRUPO | Header=GRUPO; Binding={Binding TipoCuenta, Converter={StaticResource EnumLabel}} |
| 233 | DataGridTextColumn | CÓDIGO | Header=CÓDIGO; Binding={Binding Codigo} |
| 234 | DataGridTextColumn | CUENTA | Header=CUENTA; Binding={Binding Nombre} |
| 235 | DataGridTextColumn | DEBE | Header=DEBE; Binding={Binding Debe, StringFormat='L {0:N2}'} |
| 236 | DataGridTextColumn | HABER | Header=HABER; Binding={Binding Haber, StringFormat='L {0:N2}'} |
| 237 | DataGridTextColumn | SALDO | Header=SALDO; Binding={Binding Saldo, StringFormat='L {0:N2}'} |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Configuración — `SettingsView`
Mantenimiento y permisos; preservar las tres pestañas y credenciales.

Fuente: [Views/SettingsView.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/SettingsView.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 10 | TabItem | Usuarios | Header=Usuarios |
| 26 | TextBox | {Binding EditedUser.Nombre, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding EditedUser.Nombre, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 30 | TextBox | {Binding EditedUser.NombreUsuario, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding EditedUser.NombreUsuario, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 36 | TextBox | {Binding EditedUser.UsuarioCodigo, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding EditedUser.UsuarioCodigo, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 38 | CheckBox | Activo | Content=Activo; IsChecked={Binding EditedUser.Activo} |
| 49 | PasswordBox | UserPasswordBox | Name=UserPasswordBox |
| 50 | Button | Cambiar contraseña | Content=Cambiar contraseña; Click=ChangePassword_Click |
| 53 | Button | Nuevo usuario | Content=Nuevo usuario; Command={Binding NewUserCommand}; Click=ClearPassword_Click |
| 54 | Button | Guardar usuario | Content=Guardar usuario; Click=SaveUser_Click |
| 57 | DataGrid | UsersGrid | Name=UsersGrid; ItemsSource={Binding Users}; IsReadOnly=True; CanUserAddRows=False |
| 59 | DataGridTextColumn | CÓDIGO | Header=CÓDIGO; Binding={Binding UsuarioCodigo} |
| 60 | DataGridTextColumn | NOMBRE | Header=NOMBRE; Binding={Binding Nombre} |
| 61 | DataGridTextColumn | USUARIO | Header=USUARIO; Binding={Binding NombreUsuario} |
| 62 | DataGridCheckBoxColumn | ACTIVO | Header=ACTIVO; Binding={Binding Activo} |
| 63 | DataGridTemplateColumn | ACCIONES | Header=ACCIONES |
| 67 | Button | Editar | Content=Editar; Command={Binding DataContext.EditUserCommand, RelativeSource={RelativeSource AncestorType=UserControl}}; CommandParameter={Binding}; Click=ClearPassword_Click |
| 68 | Button | Activar / desactivar | Content=Activar / desactivar; Command={Binding DataContext.ToggleUserStateCommand, RelativeSource={RelativeSource AncestorType=UserControl}}; CommandParameter={Binding} |
| 77 | TabItem | Empresa y permisos | Header=Empresa y permisos |
| 82 | TextBox | {Binding Configuration.NombreEmpresa, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding Configuration.NombreEmpresa, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 86 | TextBox | {Binding Configuration.RTN, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding Configuration.RTN, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 90 | TextBox | {Binding Configuration.Telefono, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding Configuration.Telefono, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 94 | TextBox | {Binding Configuration.Direccion, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding Configuration.Direccion, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 98 | TextBox | TaxRateBox | Text={Binding Configuration.PorcentajeISV, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True}; Name=TaxRateBox |
| 101 | ComboBox | {Binding PeriodTypes} | ItemsSource={Binding PeriodTypes}; SelectedItem={Binding Configuration.TipoPeriodoContable} |
| 108 | CheckBox | Permitir al empleado abrir caja | Content=Permitir al empleado abrir caja; IsChecked={Binding Configuration.PermitirEmpleadoAbrirCaja} |
| 109 | CheckBox | Permitir al empleado cobrar créditos | Content=Permitir al empleado cobrar créditos; IsChecked={Binding Configuration.PermitirEmpleadoCobrarCredito} |
| 110 | Button | Guardar configuración | Content=Guardar configuración; Command={Binding SaveConfigurationCommand} |
| 124 | TabItem | Códigos de acceso | Header=Códigos de acceso |
| 127 | PasswordBox | EmployeeCodeBox | Name=EmployeeCodeBox |
| 128 | Button | Guardar acceso de empleado | Content=Guardar acceso de empleado; Click=SaveEmployeeCode_Click |
| 130 | PasswordBox | AuthorizationCodeBox | Name=AuthorizationCodeBox |
| 131 | Button | Guardar autorización | Content=Guardar autorización; Click=SaveAuthorizationCode_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Código de autorización — `AuthorizationCodeWindow`
Modal de autorización; conservar seguridad.

Fuente: [Views/AuthorizationCodeWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/AuthorizationCodeWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 11 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 22 | PasswordBox | CodeBox | Name=CodeBox |
| 29 | Button | Cancelar | Content=Cancelar; IsCancel=True; Click=Cancel_Click |
| 30 | Button | Autorizar | Content=Autorizar; IsDefault=True; Click=Authorize_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Cobro en efectivo — `CashCheckoutWindow`
Modal de cobro; teclado numérico, importe exacto y validación.

Fuente: [Views/CashCheckoutWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/CashCheckoutWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 23 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 61 | TextBox | AmountBox | Name=AmountBox; IsReadOnly=True |
| 91 | Button | 7 | Tag=7; Content=7; Click=Key_Click |
| 92 | Button | 8 | Tag=8; Content=8; Click=Key_Click |
| 93 | Button | 9 | Tag=9; Content=9; Click=Key_Click |
| 94 | Button | ⌫ | Tag=⌫; Content=⌫; Click=Key_Click |
| 96 | Button | 4 | Tag=4; Content=4; Click=Key_Click |
| 97 | Button | 5 | Tag=5; Content=5; Click=Key_Click |
| 98 | Button | 6 | Tag=6; Content=6; Click=Key_Click |
| 99 | Button | C | Tag=C; Content=C; Click=Key_Click |
| 101 | Button | 1 | Tag=1; Content=1; Click=Key_Click |
| 102 | Button | 2 | Tag=2; Content=2; Click=Key_Click |
| 103 | Button | 3 | Tag=3; Content=3; Click=Key_Click |
| 104 | Button | 0 | Tag=0; Content=0; Click=Key_Click |
| 106 | Button | . | Tag=.; Content=.; Click=Key_Click |
| 107 | Button | Exacto | Content=Exacto; Click=Exact_Click |
| 113 | Button | Cancelar | Content=Cancelar; Click=Cancel_Click |
| 115 | Button | ConfirmButton | Name=ConfirmButton; Content=Confirmar cobro; Click=Confirm_Click; IsEnabled=False |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Apertura y cierre de caja — `CashSessionWindow`
Modal apertura/cierre; conservar denominaciones y acción dinámica.

Fuente: [Views/CashSessionWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/CashSessionWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 14 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 50 | TextBox | {Binding QuantityText, UpdateSourceTrigger=PropertyChanged} | Text={Binding QuantityText, UpdateSourceTrigger=PropertyChanged} |
| 70 | Button | Cancelar | Content=Cancelar; IsCancel=True; Click=Cancel_Click |
| 71 | Button | {Binding ActionLabel} | Content={Binding ActionLabel}; Click=Confirm_Click; IsEnabled={Binding IsValid} |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Registrar abono — `CreditPaymentWindow`
Modal de abono; teclado numérico y saldo completo.

Fuente: [Views/CreditPaymentWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/CreditPaymentWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 23 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 69 | TextBox | AmountBox | Name=AmountBox; IsReadOnly=True |
| 98 | Button | 7 | Tag=7; Content=7; Click=Key_Click |
| 99 | Button | 8 | Tag=8; Content=8; Click=Key_Click |
| 100 | Button | 9 | Tag=9; Content=9; Click=Key_Click |
| 101 | Button | ⌫ | Tag=⌫; Content=⌫; Click=Key_Click |
| 103 | Button | 4 | Tag=4; Content=4; Click=Key_Click |
| 104 | Button | 5 | Tag=5; Content=5; Click=Key_Click |
| 105 | Button | 6 | Tag=6; Content=6; Click=Key_Click |
| 106 | Button | C | Tag=C; Content=C; Click=Key_Click |
| 108 | Button | 1 | Tag=1; Content=1; Click=Key_Click |
| 109 | Button | 2 | Tag=2; Content=2; Click=Key_Click |
| 110 | Button | 3 | Tag=3; Content=3; Click=Key_Click |
| 111 | Button | 0 | Tag=0; Content=0; Click=Key_Click |
| 113 | Button | . | Tag=.; Content=.; Click=Key_Click |
| 114 | Button | Saldo completo | Content=Saldo completo; Click=FullBalance_Click |
| 120 | Button | Cancelar | Content=Cancelar; Click=Cancel_Click |
| 122 | Button | ConfirmButton | Name=ConfirmButton; Content=Registrar abono; Click=Confirm_Click; IsEnabled=False |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Ficha de cliente — `CustomerEditWindow`
Modal mantenimiento.

Fuente: [Views/CustomerEditWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/CustomerEditWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 27 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 34 | TextBox | NameBox | Name=NameBox; Text={Binding EditedCustomer.Nombre, UpdateSourceTrigger=PropertyChanged} |
| 36 | TextBox | PhoneBox | Name=PhoneBox; Text={Binding EditedCustomer.Telefono, UpdateSourceTrigger=PropertyChanged} |
| 38 | ComboBox | TypeBox | Name=TypeBox; ItemsSource={Binding CustomerTypes}; SelectedItem={Binding EditedCustomer.TipoCliente} |
| 41 | TextBox | IdentificationBox | Name=IdentificationBox; Text={Binding EditedCustomer.Identificacion, UpdateSourceTrigger=PropertyChanged} |
| 47 | Button | CancelButton | Name=CancelButton; Content=Cancelar; IsCancel=True; Click=Cancel_Click |
| 48 | Button | PrimaryButton | Name=PrimaryButton; Content=Crear cliente; Click=Create_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Seleccionar cliente — `CustomerPickerWindow`
Selector; conservar creación y selección, según autorización.

Fuente: [Views/CustomerPickerWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/CustomerPickerWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 46 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 60 | TextBox | SearchBox | Name=SearchBox; TextChanged=SearchBox_TextChanged |
| 63 | ListBox | CustomersList | Name=CustomersList |
| 82 | TextBox | NameBox | Name=NameBox; Text={Binding EditedCustomer.Nombre, UpdateSourceTrigger=PropertyChanged} |
| 85 | TextBox | PhoneBox | Name=PhoneBox; Text={Binding EditedCustomer.Telefono, UpdateSourceTrigger=PropertyChanged} |
| 87 | ComboBox | TypeBox | Name=TypeBox; ItemsSource={Binding CustomerTypes}; SelectedItem={Binding EditedCustomer.TipoCliente} |
| 91 | TextBox | IdentificationBox | Name=IdentificationBox; Text={Binding EditedCustomer.Identificacion, UpdateSourceTrigger=PropertyChanged} |
| 99 | Button | Cancelar | Content=Cancelar; IsCancel=True; Click=Cancel_Click |
| 100 | Button | Crear cliente | Content=Crear cliente; Visibility={Binding IsManager, Converter={StaticResource BoolVisibility}}; Click=ShowCreate_Click |
| 101 | Button | Seleccionar | Content=Seleccionar; Click=Select_Click |
| 105 | Button | Volver | Content=Volver; Click=Back_Click |
| 106 | Button | Cancelar | Content=Cancelar; IsCancel=True; Click=Cancel_Click |
| 107 | Button | Crear y seleccionar | Content=Crear y seleccionar; Click=Create_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Ficha de producto — `ProductEditWindow`
Modal mantenimiento.

Fuente: [Views/ProductEditWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/ProductEditWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 22 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 29 | TextBox | {Binding EditedProduct.Nombre, UpdateSourceTrigger=PropertyChanged} | Text={Binding EditedProduct.Nombre, UpdateSourceTrigger=PropertyChanged} |
| 31 | TextBox | {Binding EditedProduct.ProductoCodigo, UpdateSourceTrigger=PropertyChanged} | Text={Binding EditedProduct.ProductoCodigo, UpdateSourceTrigger=PropertyChanged} |
| 33 | TextBox | {Binding EditedProduct.PrecioVenta, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} | Text={Binding EditedProduct.PrecioVenta, UpdateSourceTrigger=PropertyChanged, ValidatesOnExceptions=True} |
| 40 | Button | Cancelar | Content=Cancelar; IsCancel=True; Click=Cancel_Click |
| 41 | Button | Guardar producto | Content=Guardar producto; Click=Create_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Ficha de proveedor — `SupplierEditWindow`
Modal mantenimiento.

Fuente: [Views/SupplierEditWindow.xaml](https://github.com/AmehdFM/AndisisRocaMaya/blob/f258cfc797f1a700b6c787b0e32918b12fd29c57/SistemaRocaMaya/Views/SupplierEditWindow.xaml)

**Controles relevantes declarados:**

| Línea | Control | Identificador/contenido | Propiedades funcionales visibles |
| --- | --- | --- | --- |
| 22 | Image | Consul Farma Roca Maya | Source={StaticResource ReportWordmark} |
| 28 | TextBox | {Binding EditedSupplier.Nombre, UpdateSourceTrigger=PropertyChanged} | Text={Binding EditedSupplier.Nombre, UpdateSourceTrigger=PropertyChanged} |
| 30 | TextBox | {Binding EditedSupplier.ProveedorCodigo, UpdateSourceTrigger=PropertyChanged} | Text={Binding EditedSupplier.ProveedorCodigo, UpdateSourceTrigger=PropertyChanged} |
| 32 | TextBox | {Binding EditedSupplier.RTN, UpdateSourceTrigger=PropertyChanged} | Text={Binding EditedSupplier.RTN, UpdateSourceTrigger=PropertyChanged} |
| 34 | TextBox | {Binding EditedSupplier.Telefono, UpdateSourceTrigger=PropertyChanged} | Text={Binding EditedSupplier.Telefono, UpdateSourceTrigger=PropertyChanged} |
| 36 | TextBox | {Binding EditedSupplier.Correo, UpdateSourceTrigger=PropertyChanged} | Text={Binding EditedSupplier.Correo, UpdateSourceTrigger=PropertyChanged} |
| 41 | Button | Cancelar | Content=Cancelar; IsCancel=True; Click=Cancel_Click |
| 42 | Button | Guardar proveedor | Content=Guardar proveedor; Click=Create_Click |

**Verificación pendiente:** cotejar todos los controles, estilos heredados, eventos de code-behind, viewmodels, permisos, columnas y resultados reales. Conservar comportamiento incluso si no se refleja en esta extracción.


## Generadores PDF identificados

### ReportChart.cs

| Línea | Declaración auditada |
| --- | --- |
| 33 | private static readonly string[] Colors = ["#3888C0", "#9A5B23", "#287553"]; |
| 57 | svg.Append($"<text x=\"0\" y=\"16\" font-size=\"14\" fill=\"#080818\">{Escape(Title)}</text>"); |
| 67 | svg.Append($"<path d=\"M 78,{y} H 712\" fill=\"none\" stroke=\"#D8E5ED\"/><text x=\"72\" y=\"{Number(Y(amount) + 3)}\" text-anchor=\"end\">{Escape(ReportDocument.FormatMoney(amount))}</text>"); |
| 83 | svg.Append($"<path d=\"M 78,68 V 190 M 78,{Number(Y(0))} H 712\" fill=\"none\" stroke=\"#526A7A\"/></svg>"); |

### ReportDocument.cs

| Línea | Declaración auditada |
| --- | --- |
| 29 | - LoadLogo(): Carga logotipo desde recurso incrustado. |
| 33 | protected const string Blue = "#3888C0"; |
| 34 | protected const string PaleBlue = "#EAF5FB"; |
| 35 | protected const string Divider = "#C8DCE8"; |
| 36 | private static readonly string Logo = LoadLogo(); |
| 67 | page.Size(IsLandscape ? PageSizes.Letter.Landscape() : PageSizes.Letter); |
| 68 | page.Margin(36); |
| 69 | page.DefaultTextStyle(style => style.FontSize(10).FontColor("#080818")); |
| 74 | row.RelativeItem().Text(Title).FontSize(19).SemiBold(); |
| 78 | column.Item().PaddingTop(4).Text(_period).FontColor(Blue); |
| 84 | row.RelativeItem().Text(_companyName).FontSize(8).FontColor(Blue); |
| 87 | text.DefaultTextStyle(style => style.FontSize(8)); |
| 104 | private static string LoadLogo() |

### TableReportDocument.cs

| Línea | Declaración auditada |
| --- | --- |
| 74 | var cell = table.Cell().Background(row.IsTotal ? PaleBlue : "#FFFFFF") |

Verificar cada documento invocado desde las vistas, campos institucionales, encabezados, orientación, filtros, alcance y firma. El inventario completo se encuentra en `Referencia/Auditoria-branding-Roca-Maya.html`.
