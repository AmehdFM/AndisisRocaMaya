using System.IO;
using Microsoft.Data.Sqlite;

namespace SistemaRocaMaya.Data;

/*
Determina la ubicación de la base de datos compartida dentro del repositorio.
Atributos:
- DirectoryPath: Obtiene el directorio de datos del repositorio o de la aplicación distribuida.
- FilePath: Obtiene ruta del archivo SQLite.
- ConnectionString: Genera conexión SQLite del almacenamiento.
Métodos:
Ninguno.
*/
public static class DatabaseLocation
{
    public static string DirectoryPath
    {
        get
        {
            var applicationDirectory = Path.GetDirectoryName(typeof(DatabaseLocation).Assembly.Location)!;
            for (var directory = new DirectoryInfo(applicationDirectory); directory is not null; directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, "SistemaRocaMaya.sln")))
                    return Path.Combine(directory.FullName, "database");
            }

            return Path.Combine(applicationDirectory, "database");
        }
    }

    public static string FilePath => Path.Combine(DirectoryPath, "RocaMaya.db");

    public static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = FilePath
    }.ToString();
}
