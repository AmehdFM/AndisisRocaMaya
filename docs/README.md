# Documentación vigente

La migración sustituye el almacenamiento y los modelos anteriores por EF Core SQLite, servicios y ViewModels conectados al esquema actual.

- [Inicialización, cuentas y configuración](inicializacion.md).
- [Servicios y reglas actuales](servicios.md).
- [ViewModels](viewmodels.md).
- [Vistas y gráficos](vistas.md).
- El esquema inicial de referencia está en `database/esquema.sql`; la aplicación aplica las migraciones de `SistemaRocaMaya/Data/Migrations`.
- Cada tipo y método C# incluye documentación de bloque en el código fuente.

Los documentos HTML, PDF y Word conservados del historial remoto describen la versión anterior. Sus tablas, credenciales, pantallas y ejemplos de código deben contrastarse con las guías vigentes anteriores.

## Integración del historial remoto

Se conserva el historial de main y sus recursos visuales, estilos e icono compatibles. En los conflictos prevalece la migración actual: se mantienen retirados OperationalDemoStore, los modelos y pantallas sustituidos, la capa Dapper y sus scripts de esquema y datos de demostración. Los auxiliares incorporados en remoto que dependían de esos modelos y ya no tenían consumidores también se retiran. No se incorpora una segunda inicialización de SQLite junto a EF.
