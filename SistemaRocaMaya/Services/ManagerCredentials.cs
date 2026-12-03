namespace SistemaRocaMaya.Services;

internal static class ManagerCredentials
{
    internal static bool HasValidUsernameCharacters(string username) =>
        username.All(character => char.IsLetterOrDigit(character) || character is '_' or '-' or '.');

    internal static string? PasswordError(string password)
    {
        if (password.Length < 8) return "La contraseña debe tener al menos 8 caracteres.";
        if (!password.Any(char.IsUpper)) return "Agrega al menos una mayúscula.";
        if (!password.Any(char.IsLower)) return "Agrega al menos una minúscula.";
        if (!password.Any(char.IsDigit)) return "Agrega al menos un número.";
        if (!password.Any(character => char.IsPunctuation(character) || char.IsSymbol(character)))
            return "Agrega al menos un carácter especial.";
        return null;
    }
}
