using System.IO;
using QuestPDF.Fluent;

namespace SistemaRocaMaya.Services.Reports;

/*
Genera archivos documentales portátiles y guarda resultados mediante reemplazo temporal.
Atributos:
Ninguno.
Métodos:
- Generate(ReportDocument document): Genera documento portátil como bytes.
- Save(ReportDocument document, string path, bool economy = false): Guarda documento mediante reemplazo temporal.
*/
public static class PdfExportService
{
    /* Genera documento portátil como bytes. */
    public static byte[] Generate(ReportDocument document, bool economy = false) =>
        economy ? document.InEconomyMode().GeneratePdf() : document.GeneratePdf();

    /* Guarda documento mediante reemplazo temporal. */
    public static void Save(ReportDocument document, string path, bool economy = false)
    {
        var destination = Path.GetFullPath(path);
        var temporaryPath = Path.Combine(Path.GetDirectoryName(destination)!, $".{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllBytes(temporaryPath, Generate(document, economy));
            File.Move(temporaryPath, destination, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }
}
