namespace SistemaRocaMaya.Services.Reports;

/// <summary>Conserva los criterios y las filas de la consulta que se mostró al usuario.</summary>
internal sealed record ReportSnapshot<T>(string Criteria, IReadOnlyList<T> Rows);
