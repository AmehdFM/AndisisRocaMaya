namespace SistemaRocaMaya.Services;

internal static class CustomerFields
{
    internal static bool DigitsOnly(string value) =>
        value.All(character => character is >= '0' and <= '9');

    internal static int IdentificationLimit(bool isCompany) => isCompany ? 14 : 13;

    internal static string? NameError(string? name, bool isCompany) =>
        string.IsNullOrWhiteSpace(name) ? isCompany ? "Ingrese la razón social." : "Ingrese el nombre completo." : null;

    internal static string? PhoneError(string? phone) =>
        phone is not null && !DigitsOnly(phone) ? "El teléfono solo admite números." : null;

    internal static string? IdentificationError(string? value, bool isCompany, bool requireRtn = true)
    {
        var label = isCompany ? "RTN" : "identidad";
        if (string.IsNullOrEmpty(value)) return isCompany && requireRtn ? "Ingrese el RTN." : null;
        if (!DigitsOnly(value)) return $"El campo {label} solo admite números.";
        var limit = IdentificationLimit(isCompany);
        return value.Length != limit ? $"El campo {label} debe tener {limit} dígitos." : null;
    }
}
