using SistemaRocaMaya.Data;

namespace SistemaRocaMaya.Services;

/*
Ejecuta operaciones persistentes dentro de transacciones asegurando consistencia ante fallos.
Atributos:
Ninguno.
Métodos:
- EjecutarAsync(AppDbContext context, Func<Task<T>> accion): Ejecuta transacción revirtiendo cambios fallidos.
*/
internal static class OperacionDatos
{
    /* Ejecuta transacción revirtiendo cambios fallidos. */
    public static async Task<T> EjecutarAsync<T>(AppDbContext context, Func<Task<T>> accion)
    {
        if (context.Database.CurrentTransaction is not null)
            return await accion();

        await using var transaccion = await context.Database.BeginTransactionAsync();
        try
        {
            var resultado = await accion();
            await context.SaveChangesAsync();
            await transaccion.CommitAsync();
            return resultado;
        }
        catch
        {
            await transaccion.RollbackAsync();
            context.ChangeTracker.Clear();
            throw;
        }
    }
}
