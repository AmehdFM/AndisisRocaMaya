using System.Security.Cryptography;

namespace SistemaRocaMaya.Services;

/*
Protege contraseñas y códigos mediante derivación criptográfica y comparación segura.
Atributos:
Ninguno.
Métodos:
- CrearHash(string valor): Deriva credenciales utilizando sal criptográfica.
- Verificar(string valor, string? hashGuardado): Comprueba credenciales mediante comparación constante.
*/
internal static class SeguridadContrasena
{
    /* Deriva credenciales utilizando sal criptográfica. */
    public static string CrearHash(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("La contraseña o código no puede estar vacío.");

        var sal = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(valor, sal, 100_000, HashAlgorithmName.SHA256, 32);
        return $"PBKDF2-SHA256$100000${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
    }

    /* Comprueba credenciales mediante comparación constante. */
    public static bool Verificar(string valor, string? hashGuardado)
    {
        if (string.IsNullOrWhiteSpace(valor) || string.IsNullOrWhiteSpace(hashGuardado))
            return false;

        var partes = hashGuardado.Split('$');
        if (partes.Length != 4 || partes[0] != "PBKDF2-SHA256"
            || !int.TryParse(partes[1], out var iteraciones) || iteraciones < 100_000 || iteraciones > 1_000_000)
            return false;

        try
        {
            var sal = Convert.FromBase64String(partes[2]);
            var esperado = Convert.FromBase64String(partes[3]);
            if (sal.Length != 16 || esperado.Length != 32) return false;
            var actual = Rfc2898DeriveBytes.Pbkdf2(valor, sal, iteraciones, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(actual, esperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
