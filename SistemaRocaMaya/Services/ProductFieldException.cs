namespace SistemaRocaMaya.Services;

internal sealed class ProductFieldException(string field, string message) : ArgumentException(message)
{
    public string Field { get; } = field;
}
