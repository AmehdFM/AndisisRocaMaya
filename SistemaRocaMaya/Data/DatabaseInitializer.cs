using System.IO;
using Microsoft.EntityFrameworkCore;

namespace SistemaRocaMaya.Data;

/*
Prepara almacenamiento local, aplica migraciones y carga información inicial requerida.
Atributos:
Ninguno.
Métodos:
- InitializeAsync: Aplica migraciones y carga datos.
*/
public static class DatabaseInitializer
{
    /* Aplica migraciones y carga datos. */
    public static async Task InitializeAsync(AppDbContext context)
    {
        Directory.CreateDirectory(DatabaseLocation.DirectoryPath);
        await context.Database.MigrateAsync();
        await InitialDataLoader.LoadAsync(context);
    }
}
