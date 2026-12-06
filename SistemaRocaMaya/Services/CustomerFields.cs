namespace SistemaRocaMaya.Services;

internal static class CustomerFields
{
    internal const int NameLimit = 40;

    internal static bool DigitsOnly(string value) =>
        value.All(character => character is >= '0' and <= '9');

    internal static int IdentificationLimit(bool isCompany) => isCompany ? 14 : 13;

    internal static string? NameError(string? name, bool isCompany = false) =>
        string.IsNullOrWhiteSpace(name) ? isCompany ? "Ingrese la razón social." : "Ingrese el nombre." :
        name.Trim().Length > NameLimit ? $"El nombre admite hasta {NameLimit} caracteres." : null;

    internal static string? PhoneError(string? phone) =>
        phone is not null && !DigitsOnly(phone) ? "Debe ingresar números." : null;

    internal static string? IdentificationError(string? value, bool isCompany, bool? required = null)
    {
        var label = isCompany ? "RTN" : "identidad";
        if (string.IsNullOrEmpty(value)) return (required ?? isCompany)
            ? isCompany ? "Ingrese el RTN." : "Ingrese la identidad." : null;
        if (!DigitsOnly(value)) return "Debe ingresar números.";
        var limit = IdentificationLimit(isCompany);
        return value.Length != limit ? $"El campo {label} debe tener {limit} dígitos." : null;
    }
}
