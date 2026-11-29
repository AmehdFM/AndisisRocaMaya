using System.IO;
using Microsoft.Data.Sqlite;

namespace SistemaRocaMaya.Data;

/*
Determina rutas locales y conexión SQLite utilizadas para persistir información.
Atributos:
- DirectoryPath: Obtiene directorio local del almacenamiento.
- FilePath: Obtiene ruta del archivo SQLite.
- ConnectionString: Genera conexión SQLite del almacenamiento.
Métodos:
Ninguno.
*/
public static class DatabaseLocation
{
    public static string DirectoryPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RocaMaya");

    public static string FilePath => Path.Combine(DirectoryPath, "RocaMaya.db");

    public static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = FilePath
    }.ToString();
}
