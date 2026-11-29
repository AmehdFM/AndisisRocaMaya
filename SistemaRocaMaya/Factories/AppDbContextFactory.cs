using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SistemaRocaMaya.Data;

namespace SistemaRocaMaya.Factories;

/*
Construye contextos SQLite durante operaciones de diseño del esquema persistente.
Atributos:
Ninguno.
Métodos:
- CreateDbContext: Construye contexto SQLite para diseño.
*/
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    /* Construye contexto SQLite para diseño. */
    public AppDbContext CreateDbContext(string[] args)
    {
        Directory.CreateDirectory(DatabaseLocation.DirectoryPath);
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(DatabaseLocation.ConnectionString).Options;
        return new AppDbContext(options);
    }
}
