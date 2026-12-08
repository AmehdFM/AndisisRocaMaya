using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Views;
using SistemaRocaMaya.ViewModels;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-HN");
CheckCatalog();
CheckCashCount();
CheckSaleReference();
CheckReports();

static void CheckSaleReference()
{
    var date = new DateOnly(2026, 12, 5);
    var prefixes = new[]
    {
        CodigoRegistro.Venta, CodigoRegistro.Compra, CodigoRegistro.Cliente, CodigoRegistro.Proveedor,
        CodigoRegistro.Producto, CodigoRegistro.Credito, CodigoRegistro.SesionCaja, CodigoRegistro.Usuario,
        CodigoRegistro.PeriodoContable, CodigoRegistro.AsientoContable, CodigoRegistro.CuentaContable
    };
    Require(prefixes.Distinct(StringComparer.Ordinal).Count() == prefixes.Length &&
        prefixes.All(prefix => prefix.Length is >= 1 and <= 4 && prefix.All(letter => letter is >= 'A' and <= 'Z')),
        "Los nemónicos son únicos y tienen hasta cuatro letras mayúsculas.");
    foreach (var mnemonic in prefixes)
    {
        var prefix = CodigoRegistro.Prefijo(mnemonic, date);
        var nextMonth = CodigoRegistro.Prefijo(mnemonic, date.AddMonths(1));
        Require(prefix == mnemonic + "1226" && nextMonth == mnemonic + "0127", "Orden mes y año.");
        Require(CodigoRegistro.Siguiente(prefix, []) == prefix + "0000", "La secuencia empieza en cero.");
        Require(CodigoRegistro.Siguiente(prefix, [prefix + "0000", nextMonth + "0001", prefix + "000x"]) ==
            prefix + "0001", "El consecutivo solo toma códigos válidos del mismo mes y tabla.");
        var casiLleno = Enumerable.Range(0, 999).Select(numero => prefix + numero.ToString("D4")).ToArray();
        Require(CodigoRegistro.Siguiente(prefix, casiLleno) == prefix + "0999", "Último consecutivo permitido.");
        Require(CodigoRegistro.Siguiente(prefix, [prefix + "0999"]) == prefix + "0000", "Se aprovechan números libres.");
        try
        {
            CodigoRegistro.Siguiente(prefix, casiLleno.Append(prefix + "0999"));
        }
        catch (InvalidOperationException)
        {
            continue;
        }

        throw new InvalidOperationException("Se debe detener la serie agotada.");
    }

    var monthly = ReferenciaDocumento.CrearVenta(1, "VT12260000");
    var daily = ReferenciaDocumento.CrearVenta(2, "vt2612050001");
    var legacy = ReferenciaDocumento.CrearVenta(3, "VEN-00000000000000000000000000000001");
    var external = ReferenciaDocumento.CrearVenta(4, "001-001-01-00000001");
    var purchase = ReferenciaDocumento.Crear("Compra", 5, "COM12260000", "COM-", "001-00015");
    Require(monthly.TextoParaReporte == "VT12260000" && monthly.Folio is null &&
        daily.TextoParaReporte == "vt2612050001" && daily.Folio is null, "Códigos internos de venta actuales e históricos.");
    Require(legacy.Texto == "Venta 3" && legacy.Folio is null &&
        external.Folio == "001-001-01-00000001", "Referencias anteriores y folios externos.");
    Require(purchase.TextoParaReporte == "COM12260000\nFolio 001-00015" && purchase.Folio == "001-00015",
        "Código interno y folio separado de compra.");
    Require(!CodigoVenta.EsInterno("VT13260000") && !CodigoVenta.EsInterno("VT1226000x") &&
        !CodigoVenta.EsInterno("VT12261000") && !CodigoVenta.EsInterno("vt12260000") &&
        !CodigoVenta.EsInterno("vt2612320001"), "Formatos y fechas inválidos.");
}

static void CheckCatalog()
{
    var pager = new CatalogPager();
    Require(pager.PageSize == 50, "La página inicial contiene hasta 50 registros.");
    Require(pager.PageSizes.SequenceEqual([25, 50, 100, 250]), "Tamaños aprobados.");
    var elapsed = Stopwatch.StartNew();
    foreach (var count in new[] { 0, 1, 25, 26, 50, 51, 100, 101, 249, 250, 251, 1000 })
    {
        var source = Enumerable.Range(0, count).ToArray();
        foreach (var size in pager.PageSizes)
        {
            pager.PageSize = size;
            pager.SetItems(source, "Sin registros.");
            Require(!pager.Previous.CanExecute(null) && !pager.First.CanExecute(null), "Inicio del catálogo.");
            Require(pager.EmptyMessage == (count == 0 ? "Sin registros." : ""), "Estado vacío.");
            var seen = new List<int>();
            while (true)
            {
                Require(pager.Items.Length <= size, "Límite de una página.");
                seen.AddRange(pager.Items.Cast<int>());
                if (!pager.Next.CanExecute(null)) break;
                pager.Next.Execute(null);
            }

            Require(seen.SequenceEqual(source), $"Orden y cobertura de {count} registros en páginas de {size}.");
            Require(!pager.Last.CanExecute(null), "Fin del catálogo.");
            if (count > size)
            {
                pager.Previous.Execute(null);
                Require(pager.Next.CanExecute(null), "Página anterior.");
                pager.First.Execute(null);
                pager.Last.Execute(null);
                Require(pager.Items.Cast<int>().Last() == count - 1, "Acceso a la última página.");
            }
        }
    }
    pager.SetItems(new[] { 42 }, "");
    Require(pager.Items.Cast<int>().SequenceEqual([42]), "Una consulta nueva vuelve a la primera página.");
    var agingPager = new CatalogPager(fixedPageSize: 5);
    agingPager.SetItems(Enumerable.Range(1, 5).ToArray(), "");
    Require(!agingPager.HasMultiplePages && !agingPager.Next.CanExecute(null), "Cinco clientes caben en una página.");
    agingPager.SetItems(Enumerable.Range(1, 6).ToArray(), "");
    Require(agingPager.HasMultiplePages && agingPager.Next.CanExecute(null), "El sexto cliente activa la paginación.");
    agingPager.Next.Execute(null);
    Require(agingPager.Items.Cast<int>().SequenceEqual([6]), "La segunda página conserva los clientes restantes.");
    agingPager.SetItems(new[] { 42 }, "");
    Require(!agingPager.HasMultiplePages && agingPager.Items.Cast<int>().SequenceEqual([42]),
        "Un filtro nuevo restablece la página y oculta la navegación cuando deja de hacer falta.");
    Console.WriteLine($"Catálogo: 48 casos correctos ({elapsed.Elapsed.TotalMilliseconds:F0} ms en total).");
}

static void CheckCashCount()
{
    foreach (var isClosing in new[] { false, true })
    {
        var count = new CashCountViewModel(isClosing, expectedAmount: 125.35m);
        Require(count.Rows.Select(row => row.Denomination).SequenceEqual([1m, 2m, 5m, 10m, 20m, 50m, 100m, 200m, 500m]),
            "Solo denominaciones enteras en apertura y cierre.");
        var fifty = count.Rows.Single(row => row.Denomination == 50m);
        foreach (var invalid in new[] { "", "1.5", "1,5", "-1", "+1", " 1 ", "2147483648" })
        {
            fifty.QuantityText = invalid;
            Require(!count.IsValid, $"La cantidad «{invalid}» impide confirmar.");
        }
        fifty.QuantityText = "3";
        Require(count.IsValid && fifty.Subtotal == 150m && count.TotalAmount == 150m, "Conteo entero exacto.");
        Require(fifty.DenominationText == "L 50" && fifty.SubtotalText == "L 150" && count.TotalText == "L 150",
            "Denominaciones e importes contados sin decimales.");
        Require(count.ExpectedAmountText == "L 125.35", "El importe esperado conserva centavos si existen.");
    }
    Console.WriteLine("Apertura y cierre de caja con cantidades enteras verificados.");
}

static void CheckReports()
{
    var issuer = new ReportIssuer("Empresa sintética", "08011999000000", "Dirección de prueba", "2200-1234", "Emisor de prueba");
    ReportColumn[] columns = [new("Factura"), new("Descripción", 3), new("Importe", Numeric: true)];
    var rows = Enumerable.Range(1, 180)
        .Select(index => new ReportRow([$"RM{index:D4}", $"Descripción de prueba {index} con texto largo y caracteres áéíóú.",
            index % 2 == 0 ? "L 12,345,678,901.25" : "L -1,250.00"]))
        .Append(new ReportRow(["", "Total general", "L 12,345,678,901.25"], IsTotal: true)).ToArray();
    var document = new TableReportDocument(issuer, "Libro diario", "Desde 01/12/2026 hasta 05/12/2026",
        columns, rows, landscape: true, notes: ["Importe acumulado: L 12,345,678,901.25"]);
    Require(document.FileName.StartsWith("RocaMaya_Libro_diario_", StringComparison.Ordinal), "Nombre sugerido.");
    var sw = Stopwatch.StartNew();
    Require(PdfExportService.Generate(document).AsSpan().StartsWith("%PDF-"u8), "PDF institucional.");
    Require(PdfExportService.Generate(document, economy: true).AsSpan().StartsWith("%PDF-"u8), "PDF económico.");
    var settings = new ImageGenerationSettings { RasterDpi = 72 };
    var standard = document.GenerateImages(settings).ToArray();
    var economy = document.InEconomyMode().GenerateImages(settings).ToArray();
    Require(standard.Length >= 3 && standard.Length == economy.Length, "Misma paginación en ambos modos.");
    Require(standard.All(image => SizeOfPng(image) == (792, 612)), "Carta horizontal.");
    Require(economy.All(image => SizeOfPng(image) == (792, 612)), "Carta horizontal en escala de grises.");

    var chart = new ReportChart("Evolución", ["Cero", "Déficit", "Saldo"],
        [new("Importe", [0, -1250, 1000])]);
    var empty = new TableReportDocument(issuer, "Consulta vacía", "Corte: 05/12/2026", columns, [], chart: chart);
    var portrait = empty.GenerateImages(settings).Single();
    Require(SizeOfPng(portrait) == (612, 792), "Carta vertical con tabla vacía y gráfico.");
    var kardex = new TableReportDocument(issuer, "Kardex PEPS", "Todos los movimientos",
        [new("Fecha"), new("Concepto", 1.6f),
            new("Cantidad", Numeric: true, Group: "Entradas"), new("Costo", Numeric: true, Group: "Entradas"),
            new("Cantidad", Numeric: true, Group: "Salidas"), new("Costo unit.", Numeric: true, Group: "Salidas"),
            new("Cantidad", Numeric: true, Group: "Existencias"), new("Costo unit.", Numeric: true, Group: "Existencias")],
        [new(["06/12/2026", "Compra 42", "6", "L 10.00", "", "", "6", "L 10.00"])], landscape: true);
    Require(PdfExportService.Generate(kardex).AsSpan().StartsWith("%PDF-"u8), "Kardex con encabezados agrupados.");
    var aging = new[]
    {
        new SistemaRocaMaya.Services.Resultados.AntiguedadSaldo(1, "Cliente uno", 1, new DateOnly(2026, 10, 1), 500m, 68, 0m, 0m, 0m, 500m, 0m),
        new SistemaRocaMaya.Services.Resultados.AntiguedadSaldo(2, "Cliente dos", 2, new DateOnly(2026, 12, 20), 200m, 0, 200m, 0m, 0m, 0m, 0m)
    };
    SistemaRocaMaya.Services.Resultados.SaldoCuentaReporte Account(string name, SistemaRocaMaya.Models.TipoCuenta type, decimal debit, decimal credit) =>
        new(1, "C1", "11", name, type, SistemaRocaMaya.Models.NaturalezaCuenta.Deudora, debit, credit, 0m);
    SistemaRocaMaya.Services.Resultados.SaldoCuentaReporte[] accounts =
    [
        Account("Caja", SistemaRocaMaya.Models.TipoCuenta.Activo, 5000m, 0m), Account("Inventario", SistemaRocaMaya.Models.TipoCuenta.Activo, 3000m, 0m),
        Account("Proveedores", SistemaRocaMaya.Models.TipoCuenta.Pasivo, 0m, 2000m), Account("Capital", SistemaRocaMaya.Models.TipoCuenta.Patrimonio, 0m, 6000m),
        Account("Ventas", SistemaRocaMaya.Models.TipoCuenta.Ingreso, 0m, 9000m), Account("Costo de ventas", SistemaRocaMaya.Models.TipoCuenta.Costo, 6000m, 0m),
        Account("Alquiler", SistemaRocaMaya.Models.TipoCuenta.Gasto, 1500m, 0m), Account("Fletes", SistemaRocaMaya.Models.TipoCuenta.Gasto, 500m, 0m)
    ];
    var fullIncome = new SistemaRocaMaya.Services.Resultados.EstadoResultadosReporte(accounts, 9000m, 6000m, 2000m, 1000m);
    var fullPosition = new SistemaRocaMaya.Services.Resultados.SituacionFinancieraReporte(accounts, 8000m, 2000m, 6000m, 0m, 0m);
    var summaries = new IDocument[]
    {
        new AgingSummaryDocument(issuer, new DateOnly(2026, 12, 8), aging),
        new AgingSummaryDocument(issuer, new DateOnly(2026, 12, 8), []),
        new FinancialIndicatorsDocument(issuer, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 8),
            [new("Liquidez corriente", 1.25m, "veces", "Capacidad de pago.", "Ideal > 1.5", 1.5m, false,
                [new("nov 26", 1.1m), new("Consulta", 1.25m)]),
             new("Margen neto", null, "%", "Utilidad sobre ventas.", "", null, false, [new("nov 26", null), new("Consulta", null)])]),
        new FinancialPositionDocument(issuer, new DateOnly(2026, 12, 8),
            new(Array.Empty<SistemaRocaMaya.Services.Resultados.SaldoCuentaReporte>(), 0m, 0m, 0m, 0m, 0m)),
        new IncomeStatementDocument(issuer, "Diciembre 2026",
            new(Array.Empty<SistemaRocaMaya.Services.Resultados.SaldoCuentaReporte>(), 0m, 0m, 0m, 0m), ["dic 26"],
            [new(Array.Empty<SistemaRocaMaya.Services.Resultados.SaldoCuentaReporte>(), 0m, 0m, 0m, 0m)]),
        new IncomeStatementDocument(issuer, "Noviembre – Diciembre 2026", fullIncome, ["nov 26", "dic 26"], [fullIncome, fullIncome]),
        new FinancialPositionDocument(issuer, new DateOnly(2026, 12, 8), fullPosition)
    };
    Require(summaries.All(document => document.GenerateImages(settings).Count() == 1), "Los informes sintetizados caben en una página.");
    Console.WriteLine($"Documentos: PDF generado, {standard.Length} páginas en ambos modos y Carta vertical ({sw.Elapsed.TotalMilliseconds:F0} ms).");
}

static (int Width, int Height) SizeOfPng(byte[] image) =>
    (BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(16)), BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(20)));

static void Require(bool passed, string message)
{
    if (!passed) throw new InvalidOperationException(message);
}
