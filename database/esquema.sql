CREATE TABLE Proveedor (
    ProveedorID INTEGER PRIMARY KEY,
    ProveedorCodigo TEXT,
    Nombre TEXT,
    RTN TEXT,
    Telefono TEXT,
    Correo TEXT
);

CREATE TABLE Producto (
    ProductoID INTEGER PRIMARY KEY,
    ProductoCodigo TEXT,
    Nombre TEXT,
    PrecioVenta REAL,
    Costo REAL,
    Cantidad INTEGER
);

CREATE TABLE FacturaCompra (
    FacturaCompraID INTEGER PRIMARY KEY,
    ProveedorID INTEGER,
    FacturaCompraCodigo TEXT,
    Fecha TEXT,
    TipoPago TEXT,
    Subtotal REAL,
    Impuesto REAL,
    Total REAL,
    FOREIGN KEY (ProveedorID) REFERENCES Proveedor (ProveedorID)
);

CREATE TABLE FacturaCompraDetalle (
    FacturaCompraDetalleID INTEGER PRIMARY KEY,
    FacturaCompraID INTEGER,
    ProductoID INTEGER,
    Cantidad INTEGER,
    CantidadDisponible INTEGER,
    CostoUnitario REAL,
    Impuesto REAL,
    Subtotal REAL,
    FOREIGN KEY (FacturaCompraID) REFERENCES FacturaCompra (FacturaCompraID),
    FOREIGN KEY (ProductoID) REFERENCES Producto (ProductoID)
);

CREATE TABLE Cliente (
    ClienteID INTEGER PRIMARY KEY,
    ClienteCodigo TEXT,
    TipoCliente TEXT,
    Nombre TEXT,
    Identificacion TEXT,
    Telefono TEXT
);

CREATE TABLE FacturaVenta (
    FacturaVentaID INTEGER PRIMARY KEY,
    ClienteID INTEGER,
    FacturaVentaCodigo TEXT,
    Fecha TEXT,
    TipoPago TEXT,
    Subtotal REAL,
    Impuesto REAL,
    Total REAL,
    FOREIGN KEY (ClienteID) REFERENCES Cliente (ClienteID)
);

CREATE TABLE Credito (
    CreditoID INTEGER PRIMARY KEY,
    ClienteID INTEGER,
    FacturaVentaID INTEGER UNIQUE,
    CreditoCodigo TEXT,
    MontoCapital REAL,
    TasaInteres REAL,
    SaldoCapital REAL,
    SaldoInteres REAL,
    FechaInicio TEXT,
    FechaVencimiento TEXT,
    Estado TEXT,
    FOREIGN KEY (ClienteID) REFERENCES Cliente (ClienteID),
    FOREIGN KEY (FacturaVentaID) REFERENCES FacturaVenta (FacturaVentaID)
);

CREATE TABLE AbonoCredito (
    AbonoCreditoID INTEGER PRIMARY KEY,
    CreditoID INTEGER,
    Fecha TEXT,
    MontoTotal REAL,
    AbonoInteres REAL,
    AbonoCapital REAL,
    FOREIGN KEY (CreditoID) REFERENCES Credito (CreditoID)
);

CREATE TABLE FacturaVentaDetalle (
    FacturaVentaDetalleID INTEGER PRIMARY KEY,
    FacturaVentaID INTEGER,
    ProductoID INTEGER,
    Cantidad INTEGER,
    PrecioUnitario REAL,
    CostoUnitario REAL,
    Impuesto REAL,
    Subtotal REAL,
    FOREIGN KEY (FacturaVentaID) REFERENCES FacturaVenta (FacturaVentaID),
    FOREIGN KEY (ProductoID) REFERENCES Producto (ProductoID)
);

CREATE TABLE SesionCaja (
    SesionCajaID INTEGER PRIMARY KEY,
    SesionCajaCodigo TEXT,
    Fecha TEXT,
    HoraApertura TEXT,
    HoraCierre TEXT,
    MontoInicial REAL,
    TotalVentasContado REAL,
    TotalOtrosIngresos REAL,
    TotalEgresos REAL,
    MontoEsperado REAL,
    MontoRealContado REAL,
    Diferencia REAL,
    Estado TEXT
);

CREATE TABLE MovimientoCaja (
    MovimientoCajaID INTEGER PRIMARY KEY,
    SesionCajaID INTEGER,
    FacturaVentaID INTEGER,
    AbonoCreditoID INTEGER,
    FacturaCompraID INTEGER,
    Fecha TEXT,
    TipoMovimiento TEXT,
    Concepto TEXT,
    Monto REAL,
    FOREIGN KEY (SesionCajaID) REFERENCES SesionCaja (SesionCajaID),
    FOREIGN KEY (FacturaVentaID) REFERENCES FacturaVenta (FacturaVentaID),
    FOREIGN KEY (AbonoCreditoID) REFERENCES AbonoCredito (AbonoCreditoID),
    FOREIGN KEY (FacturaCompraID) REFERENCES FacturaCompra (FacturaCompraID)
);

CREATE TABLE PeriodoContable (
    PeriodoContableID INTEGER PRIMARY KEY,
    PeriodoContableCodigo TEXT,
    Anio INTEGER,
    Mes INTEGER,
    FechaInicio TEXT,
    FechaFin TEXT,
    Estado TEXT
);

CREATE TABLE CuentaContable (
    CuentaContableID INTEGER PRIMARY KEY,
    CuentaPadreID INTEGER,
    CuentaContableCodigo TEXT,
    Nombre TEXT,
    TipoCuenta TEXT,
    Naturaleza TEXT,
    EsCuentaSistema INTEGER,
    Activa INTEGER,
    FOREIGN KEY (CuentaPadreID) REFERENCES CuentaContable (CuentaContableID)
);

CREATE TABLE AsientoContable (
    AsientoContableID INTEGER PRIMARY KEY,
    PeriodoContableID INTEGER,
    FacturaVentaID INTEGER,
    FacturaCompraID INTEGER,
    AbonoCreditoID INTEGER,
    MovimientoCajaID INTEGER,
    AsientoContableCodigo TEXT,
    Fecha TEXT,
    Descripcion TEXT,
    FOREIGN KEY (PeriodoContableID) REFERENCES PeriodoContable (PeriodoContableID),
    FOREIGN KEY (FacturaVentaID) REFERENCES FacturaVenta (FacturaVentaID),
    FOREIGN KEY (FacturaCompraID) REFERENCES FacturaCompra (FacturaCompraID),
    FOREIGN KEY (AbonoCreditoID) REFERENCES AbonoCredito (AbonoCreditoID),
    FOREIGN KEY (MovimientoCajaID) REFERENCES MovimientoCaja (MovimientoCajaID)
);

CREATE TABLE AsientoContableDetalle (
    AsientoContableDetalleID INTEGER PRIMARY KEY,
    AsientoContableID INTEGER,
    CuentaContableID INTEGER,
    Debe REAL,
    Haber REAL,
    FOREIGN KEY (AsientoContableID) REFERENCES AsientoContable (AsientoContableID),
    FOREIGN KEY (CuentaContableID) REFERENCES CuentaContable (CuentaContableID)
);

CREATE TABLE Usuario (
    UsuarioID INTEGER PRIMARY KEY,
    UsuarioCodigo TEXT,
    Nombre TEXT,
    NombreUsuario TEXT,
    ContrasenaHash TEXT,
    Activo INTEGER
);

CREATE TABLE Configuracion (
    ConfiguracionID INTEGER PRIMARY KEY,
    NombreEmpresa TEXT,
    RTN TEXT,
    Telefono TEXT,
    Direccion TEXT,
    PorcentajeISV REAL,
    TipoPeriodoContable TEXT,
    CodigoAccesoEmpleadoHash TEXT,
    PermitirEmpleadoAbrirCaja INTEGER,
    PermitirEmpleadoCobrarCredito INTEGER,
    CodigoAutorizacionOperacionHash TEXT
);
