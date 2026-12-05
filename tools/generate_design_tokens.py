"""Genera los recursos compilados de Roca Maya a partir del JSON aprobado."""

import argparse
import json
import re
import sys
from decimal import Decimal
from pathlib import Path
from xml.sax.saxutils import escape

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "docs/RocaMaya_DesignSystem_v0.9.0/RocaMaya_DesignTokens.json"
OUTPUT = ROOT / "SistemaRocaMaya/Assets/Generated"
HEX_COLOR = re.compile(r"#[0-9a-fA-F]{6}")
TOKEN_NAME = re.compile(r"[A-Z0-9][A-Za-z0-9]*")
WEIGHTS = {400: "Normal", 500: "Medium", 600: "SemiBold", 700: "Bold"}
WPF_NON_DIMENSIONS = {
    "Layout.Columns", "Icon.ViewBox", "DataGrid.PageSizeDefault",
    "Toast.MaxVisible",
}

TEXT_PATHS = {
    "Button.DefaultSize", "Button.Presentation", "Chart.LegendPosition",
    "DataGrid.DefaultDensity", "Input.DefaultSize", "Kpi.Presentation", "Logo.Location",
    "Report.Orientation", "Report.Paper", "Toast.Position", "Typography.Family",
    "Typography.ReportFallback",
}
BOOLEAN_PATHS = {"Kpi.HistoricalTrend", "Logo.PreserveAspect", "Typography.TabularNumerals"}
SIZE_GROUPS = ("Dialog.Sizes.", "Logo.WpfBoxes.", "Report.PaperSizesMm.",
               "Report.LogoBoxesMm.", "Report.ChartSizesMm.")
ARRAY_LENGTHS = {
    "Chart.BarRadiusRange": 2, "Chart.Donut.Diameters": 3, "Chart.Donut.RecommendedCategories": 2,
    "Chart.Donut.SegmentGap": 2, "DataGrid.ActionColumnWidths": 3, "DataGrid.PageSizes": 4,
    "Layout.Breakpoints.TargetWindow": 2, "Logo.IconSizes": 5, "SelectionControl.Checkbox": 2,
    "SelectionControl.Radio": 2, "SelectionControl.Switch": 2, "Typography.Weights": 4,
}


def unique_object(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"Clave JSON duplicada: {key}")
        result[key] = value
    return result


def is_color(path):
    return (
        path.startswith("Color.")
        and not path.startswith(("Color.Chart.CategoricalOrder", "Color.Chart.Comparison."))
        or path.endswith(("Background", "Foreground"))
        or path == "Button.SecondaryBorder"
    )


def number_unit(path):
    if path.startswith("Report."):
        if "Mm" in path:
            return "mm"
        if "Pt" in path:
            return "pt"
        if path.endswith(("Weight", "RasterDpiReference")):
            return "scalar"
        raise ValueError(f"{path}: falta una unidad de reporte (Mm o Pt)")
    if path.startswith(("Motion.", "Toast.DurationMs.", "Quality.PerformanceTargetsMs.")):
        return "ms"
    if path.endswith(("Opacity", "Fraction")):
        return "fraction"
    if path in WPF_NON_DIMENSIONS or path.startswith("Quality."):
        return "scalar"
    return "dip"


def read_tokens(path):
    with path.open(encoding="utf-8") as stream:
        document = json.load(stream, object_pairs_hook=unique_object, parse_float=Decimal)
    if not isinstance(document, dict) or not isinstance(document.get("$meta"), dict):
        raise ValueError("Se requiere un objeto de tokens con metadatos")

    tokens = {}

    def collect(children, parent=""):
        for name, value in children.items():
            key = f"{parent}.{name}" if parent else name
            if not TOKEN_NAME.fullmatch(name):
                raise ValueError(f"{key}: nombre de token inválido")
            if isinstance(value, dict) and "ref" not in value:
                if not value:
                    raise ValueError(f"{key}: grupo vacío")
                collect(value, key)
            else:
                tokens[key] = value

    collect({key: value for key, value in document.items() if key != "$meta"})
    if not tokens:
        raise ValueError("El documento no contiene tokens")

    resolved = {}

    def resolve(key, trail=()):
        if key in resolved:
            return resolved[key]
        if key in trail:
            raise ValueError("Referencia cíclica: " + " → ".join((*trail, key)))
        if key not in tokens:
            raise ValueError(f"Referencia inexistente: {key}")
        value = tokens[key]
        if isinstance(value, dict):
            target = value["ref"]
            if set(value) != {"ref"} or not isinstance(target, str):
                raise ValueError(f"{key}: se esperaba un objeto con una sola referencia")
            value = resolve(target, (*trail, key))
            if isinstance(value, list) or value is None or is_color(key) != is_color(target):
                raise ValueError(f"{key}: tipo incompatible con {target}")
            if type(value) in (int, Decimal) and number_unit(key) != number_unit(target):
                raise ValueError(f"{key}: unidad incompatible con {target}")
            if not is_color(key) and type(value) not in (int, Decimal):
                raise ValueError(f"{key}: se esperaba una referencia numérica o de color")
        validate_value(key, value)
        resolved[key] = value
        return value

    for key in tokens:
        resolve(key)
    return resolved


def validate_value(key, value):
    if is_color(key):
        colors = value if isinstance(value, list) else [value]
        color_array = key == "Color.Chart.Diverging" or key.startswith("Color.Chart.Sequential.")
        if color_array != isinstance(value, list) or not colors or not all(
            isinstance(color, str) and HEX_COLOR.fullmatch(color) for color in colors
        ):
            raise ValueError(f"{key}: se esperaba un color #RRGGBB o una lista según el token")
        return
    if key == "Color.Chart.CategoricalOrder":
        if not isinstance(value, list) or not value or not all(
            isinstance(item, str) and TOKEN_NAME.fullmatch(item) for item in value
        ):
            raise ValueError(f"{key}: se esperaba una lista de familias")
        return
    if key in TEXT_PATHS or key.startswith(("Color.Chart.Comparison.", "Typography.Formats.")):
        if not isinstance(value, str) or not value.strip():
            raise ValueError(f"{key}: se esperaba texto")
        return
    if key in BOOLEAN_PATHS:
        if type(value) is not bool:
            raise ValueError(f"{key}: se esperaba un booleano")
        return
    if key.startswith("DataGrid.Columns.") and key.endswith(".Preferred") and value == "flex":
        return
    if value is None and (key.startswith("Chart.Sizes.") and key.endswith("Font")
                          or key == "Toast.DurationMs.Error"):
        return

    length = 2 if key.startswith(SIZE_GROUPS) else ARRAY_LENGTHS.get(key)
    if length is None:
        validate_number(key, value)
        return
    if not isinstance(value, list) or len(value) != length:
        raise ValueError(f"{key}: se esperaba una lista de {length} números")
    for item in value:
        validate_number(key, item)


def validate_number(key, value):
    if type(value) not in (int, Decimal):
        raise ValueError(f"{key}: se esperaba un número")
    unit = number_unit(key)
    if not 0 <= value <= (1 if unit == "fraction" else 2_147_483_647):
        raise ValueError(f"{key}: valor fuera de rango ({unit})")
    if key.endswith("Weight") or key == "Typography.Weights":
        if type(value) is not int or value not in WEIGHTS:
            raise ValueError(f"{key}: peso tipográfico inválido")
    if unit == "ms" and type(value) is not int:
        raise ValueError(f"{key}: se esperaban milisegundos enteros")


def numeric(value):
    return format(value, "f") if isinstance(value, Decimal) else str(value)


def render_xaml(tokens):
    lines = [
        "<!-- Archivo generado por tools/generate_design_tokens.py. -->",
        '<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"',
        '                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"',
        '                    xmlns:sys="clr-namespace:System;assembly=mscorlib">',
    ]

    def add(kind, key, value):
        lines.append(f'    <{kind} x:Key="RocaMaya.{key}">{value}</{kind}>')

    for path, value in sorted(tokens.items()):
        if is_color(path) and isinstance(value, str):
            add("Color", path, value)
            lines.append(
                f'    <SolidColorBrush x:Key="RocaMaya.{path}.Brush" '
                f'Color="{{StaticResource RocaMaya.{path}}}" />'
            )
        elif path == "Typography.Family":
            add("FontFamily", path, escape(value))
        elif type(value) in (int, Decimal):
            if path.endswith("Weight") and not path.startswith("Report."):
                add("FontWeight", path, WEIGHTS[value])
            elif number_unit(path) == "dip" or path == "Icon.ViewBox":
                add("sys:Double", path, numeric(value))
                if path.startswith("Geometry.Radius.") or path in {"Button.Radius", "Input.Radius", "Dialog.Radius"}:
                    add("CornerRadius", f"{path}.CornerRadius", numeric(value))
                if path.startswith("Geometry.Border.") or path in {"Layout.PageMargin", "Layout.ContainerPadding", "Button.Border", "Dialog.Padding", "Toast.Padding"}:
                    add("Thickness", f"{path}.Thickness", numeric(value))

    for path in ("Button.Sizes.MD", "Input.Sizes.SM", "Input.Sizes.LG", "DataGrid.Density.Compact"):
        horizontal = numeric(tokens[f"{path}.PaddingHorizontal"])
        vertical = numeric(tokens.get(f"{path}.PaddingVertical", 0))
        add("Thickness", f"{path}.Padding", f"{horizontal},{vertical}")
    directional_thicknesses = {
        "Geometry.Border.Selection": ("Start",),
        "Geometry.Border.Semantic": ("Start",),
        "Spacing.XS": ("End", "Top"),
        "Spacing.SM": ("Start", "Top", "End", "Bottom"),
    }
    sides = ("Start", "Top", "End", "Bottom")
    for path, directions in directional_thicknesses.items():
        for direction in directions:
            thickness = ",".join(numeric(tokens[path]) if side == direction else "0" for side in sides)
            add("Thickness", f"{path}.{direction}Thickness", thickness)
    for width in ("Expanded", "Collapsed"):
        horizontal = numeric(tokens[f"Layout.Sidebar.Padding{width}"])
        vertical = numeric(tokens["Layout.Sidebar.PaddingCollapsed"])
        add("Thickness", f"Layout.Sidebar.Padding{width}.Thickness", f"{horizontal},{vertical}")
    add("Thickness", "Layout.Gaps.IconText.StartThickness", f"{numeric(tokens['Layout.Gaps.IconText'])},0,0,0")
    for size in ("LG", "SM", "XS"):
        width, height = tokens[f"Logo.WpfBoxes.{size}"]
        add("sys:Double", f"Logo.WpfBoxes.{size}.Width", numeric(width))
        add("sys:Double", f"Logo.WpfBoxes.{size}.Height", numeric(height))
    add("CornerRadius", "Toast.Radius.CornerRadius", numeric(tokens["Toast.Radius"]))
    add("sys:Double", "Dialog.OverlayOpacity", numeric(tokens["Dialog.OverlayOpacity"]))
    add("sys:Double", "DataGrid.ActionColumnWidths.One", numeric(tokens["DataGrid.ActionColumnWidths"][0]))

    lines.append("</ResourceDictionary>")
    return "\n".join(lines) + "\n"


def csharp_type(value):
    return {str: "string", int: "int", Decimal: "double", bool: "bool", type(None): "int?"}[type(value)]


def csharp_value(value):
    if isinstance(value, str):
        return json.dumps(value, ensure_ascii=False)
    if isinstance(value, bool):
        return str(value).lower()
    if value is None:
        return "null"
    return numeric(value)


def render_csharp(tokens):
    lines = [
        "// <auto-generated/>",
        "// Generado por tools/generate_design_tokens.py.",
        "using System;",
        "using System.Collections.Generic;",
        "",
        "namespace SistemaRocaMaya.Assets;",
        "",
        "internal static class RocaMayaTokens",
        "{",
    ]
    groups = {}
    for path, value in sorted(tokens.items()):
        *parents, name = path.split(".")
        group = groups
        for parent in parents:
            group = group.setdefault(parent, {})
        group[name] = value

    def write(group, indent="    "):
        for name, value in group.items():
            if name[0].isdigit():
                name = "_" + name
            if isinstance(value, dict):
                lines.extend([f"{indent}internal static class {name}", f"{indent}{{"])
                write(value, indent + "    ")
                lines.append(f"{indent}}}")
            elif isinstance(value, list):
                element_type = "double" if any(isinstance(item, Decimal) for item in value) else csharp_type(value[0])
                values = ", ".join(map(csharp_value, value))
                lines.append(
                    f"{indent}internal static IReadOnlyList<{element_type}> {name} {{ get; }} = "
                    f"Array.AsReadOnly<{element_type}>([{values}]);"
                )
            elif value is None:
                lines.append(f"{indent}internal static readonly int? {name} = null;")
            else:
                lines.append(f"{indent}internal const {csharp_type(value)} {name} = {csharp_value(value)};")

    write(groups)
    lines.append("}")
    return "\n".join(lines) + "\n"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="Comprueba la generación sin escribir archivos")
    args = parser.parse_args()
    try:
        tokens = read_tokens(SOURCE)
        outputs = {
            OUTPUT / "RocaMayaTokens.xaml": render_xaml(tokens),
            OUTPUT / "RocaMayaTokens.g.cs": render_csharp(tokens),
        }
        for path, content in outputs.items():
            if args.check:
                if not path.is_file() or path.read_text(encoding="utf-8") != content:
                    raise ValueError(f"{path.relative_to(ROOT)}: desactualizado, ejecute el generador")
            else:
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_text(content, encoding="utf-8", newline="\n")
    except (OSError, ValueError) as error:
        print(error, file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
