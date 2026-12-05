import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path
from xml.etree import ElementTree

from generate_design_tokens import ROOT, SOURCE, read_tokens, render_csharp, render_xaml


class DesignTokensTests(unittest.TestCase):
    def setUp(self):
        self.document = json.loads(SOURCE.read_text(encoding="utf-8"))

    def read_modified_tokens(self):
        with tempfile.TemporaryDirectory() as directory:
            source = Path(directory) / "tokens.json"
            source.write_text(json.dumps(self.document), encoding="utf-8")
            return read_tokens(source)

    def test_approved_aliases_have_the_same_values_in_both_outputs(self):
        tokens = read_tokens(SOURCE)
        self.assertEqual(tokens["Layout.PageMargin"], tokens["Spacing.SM"])
        self.assertEqual(tokens["Button.PrimaryBackground"], tokens["Color.Action.Primary.Normal"])
        self.assertEqual(tokens["Report.HeaderBackground"], tokens["Color.Brand.Navigation"])
        self.assertIn('PrimaryBackground = "#193A52";', render_csharp(tokens))
        xaml = render_xaml(tokens)
        self.assertIn('RocaMaya.Button.PrimaryBackground">#193A52</Color>', xaml)
        self.assertIn('RocaMaya.Layout.PageMargin.Thickness">8</Thickness>', xaml)
        self.assertNotIn("RocaMaya.Report.MarginMm", xaml)

    def test_missing_and_cyclic_references_are_rejected(self):
        for target, error in (("Spacing.Inexistente", "inexistente"), ("Layout.PageMargin", "cíclica")):
            with self.subTest(target=target):
                self.document["Layout"]["PageMargin"]["ref"] = target
                with self.assertRaisesRegex(ValueError, error):
                    self.read_modified_tokens()

    def test_unit_mismatch_is_rejected(self):
        self.document["Layout"]["PageMargin"]["ref"] = "Report.MarginMm"
        with self.assertRaisesRegex(ValueError, "unidad incompatible"):
            self.read_modified_tokens()

    def test_invalid_token_types_are_rejected(self):
        for value in ("8px", True, [8, 8], -1):
            with self.subTest(value=value):
                self.document["Spacing"]["SM"] = value
                with self.assertRaisesRegex(ValueError, "Spacing.SM"):
                    self.read_modified_tokens()

    def test_duplicate_json_key_is_rejected(self):
        with tempfile.TemporaryDirectory() as directory:
            source = Path(directory) / "duplicate.json"
            source.write_text('{"$meta": {}, "Spacing": {"SM": 8, "SM": 4}}', encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "duplicada"):
                read_tokens(source)

    def test_compatibility_brushes_match_legacy_colors(self):
        namespace = "{http://schemas.microsoft.com/winfx/2006/xaml/presentation}"
        key = "{http://schemas.microsoft.com/winfx/2006/xaml}Key"
        palette = ElementTree.parse(ROOT / "SistemaRocaMaya/Assets/ColorPalette.xaml").getroot()
        legacy_colors = {entry.attrib[key]: entry.text for entry in palette.findall(namespace + "Color")}
        approved = read_tokens(SOURCE)
        aliases = 0
        for brush in palette.findall(namespace + "SolidColorBrush"):
            resource = brush.attrib["Color"].removeprefix("{StaticResource ").removesuffix("}")
            if resource.startswith("RocaMaya.Color."):
                aliases += 1
                self.assertEqual(legacy_colors[brush.attrib[key].removesuffix("Brush")],
                                 approved[resource.removeprefix("RocaMaya.")])
        self.assertGreater(aliases, 0)

    def test_saved_outputs_match_current_tokens(self):
        subprocess.run(
            [sys.executable, str(ROOT / "tools/generate_design_tokens.py"), "--check"], check=True
        )
