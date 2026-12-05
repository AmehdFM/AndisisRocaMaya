# Roca Maya · Fase 2 de migración

La fuente de los recursos aprobados es [RocaMaya_DesignTokens.json](RocaMaya_DesignSystem_v0.9.0/RocaMaya_DesignTokens.json). La aplicación consume los archivos compilados de [Assets/Generated](../SistemaRocaMaya/Assets/Generated). El generador requiere Python 3.10 o posterior y su biblioteca estándar. El build habitual de Visual Studio usa los recursos versionados y puede ejecutarse sin Python.

## Regeneración y comprobación

Desde la raíz del repositorio:

```sh
python tools/generate_design_tokens.py
python tools/generate_design_tokens.py --check
python -B -m unittest discover -s tools -v
dotnet build SistemaRocaMaya.sln
```

En Linux se puede compilar para Windows con `dotnet build SistemaRocaMaya.sln -p:EnableWindowsTargeting=true`. Editar el JSON cuando exista una revisión aprobada y ejecutar el generador para actualizar las dos salidas. La comprobación `--check` devuelve un error si alguna salida falta o difiere.

## Consumo de recursos

- XAML usa claves con el prefijo `RocaMaya.`, por ejemplo `{StaticResource RocaMaya.Button.PrimaryBackground.Brush}` y `{StaticResource RocaMaya.Layout.PageMargin.Thickness}`. `ColorPalette.xaml` registra el diccionario generado y conserva las claves heredadas. Los 11 pinceles que coincidían exactamente con valores aprobados ahora se abastecen del diccionario generado. Los demás siguen usando los valores de la línea base hasta migrar el componente que los consume.
- C# usa `RocaMayaTokens`, por ejemplo `RocaMayaTokens.Color.Brand.Primary` y `RocaMayaTokens.Report.MarginMm`. Las medidas documentales mantienen sus unidades explícitas en los nombres. El reporte base ya obtiene del código generado el blanco del papel, el color de texto y el azul del logotipo, equivalentes a los valores anteriores.
- La clave generada de cada token se deriva de su ruta en el JSON. Los alias se resuelven al generar. El generador comprueba claves duplicadas, referencias faltantes o cíclicas, tipos, formatos de color y compatibilidad de unidades.

## Evidencia del lote

- Generación reproducible y siete pruebas automatizadas correctas, incluida la igualdad de los colores de compatibilidad.
- Compilación cruzada del proyecto WPF con SDK 8.0.422, cero advertencias y cero errores. La solución .NET no contiene un proyecto de pruebas.
- Pendiente en Windows la carga interactiva de recursos y la comparación visual del renderizado y de las salidas de referencia. La [fase 1](RocaMaya_Migracion_Fase1.md) documenta las comprobaciones de comportamiento. La fase 3 usará Clientes como catálogo piloto con los recursos compilados.
