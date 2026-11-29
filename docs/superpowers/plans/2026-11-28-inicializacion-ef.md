# Inicialización con EF Core SQLite

Objetivo: preparar creación y evolución del esquema mediante migraciones, cargar los datos iniciales y conectar la inicialización antes del acceso, sin compilar ni ejecutar.

- [x] Definir una ubicación estable de SQLite y una factory de contexto para las herramientas de EF.
- [x] Preparar la migración inicial, su modelo de destino y snapshot independientes del modelo vivo.
- [x] Crear DatabaseInitializer para aplicar migraciones y después cargar datos.
- [x] Crear InitialDataLoader con configuración, catálogo de cuentas, administrador y período actual.
- [x] Conectar la inicialización al acceso con estado ocupado y manejo de errores.
- [x] Revisar estáticamente esquema, relaciones, datos, repetición de arranque y código; revisión independiente.

Restricciones: código C# simple y sin comentarios; no crear tabla de roles ni usuario empleado; no guardar contraseñas/códigos en texto en SQLite; no compilar, ejecutar proyecto, migraciones o inicializador. La migración y snapshot iniciales se preparan como código fuente y no se presentan como generados mediante dotnet ef.

Valores propuestos para revisión: admin con la contraseña solicitada; empleado 0000; autorización 1234; empresa Consul Farma Roca Maya; contacto vacío; ISV cero configurable; período mensual; permisos de empleado desactivados. Los hashes usan SeguridadContrasena existente. Se agregan únicamente datos faltantes, sin restablecer contraseñas, códigos o configuración en futuros arranques. El usuario inicial solo se crea si la tabla de usuarios está vacía. Se abre el período calendario actual si no existe uno que cubra la fecha, sin reabrir períodos cerrados ni superponerlos. No se inventan productos, saldos o transacciones.

Esquema futuro: modificar modelos y AppDbContext, crear una migración nueva y conservar la historia existente. DatabaseInitializer aplica esas migraciones; InitialDataLoader no define tablas. El snapshot de la migración inicial debe quedar congelado y no referenciar la configuración viva de AppDbContext.

Validación: correspondencia estática de 17 tablas, 135 campos, 21 relaciones e índices; 50 cuentas; 113 archivos C# sin errores de sintaxis, XML válido y revisión independiente. Sin compilación ni ejecución; la validación con EF queda pendiente.
