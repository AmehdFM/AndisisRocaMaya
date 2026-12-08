import hashlib
import unittest
from xml.etree import ElementTree as Xml

from generate_design_tokens import ROOT, SOURCE, read_tokens

ASSETS = ROOT / "SistemaRocaMaya/Assets"
VIEWS = ROOT / "SistemaRocaMaya/Views"
WPF = "{http://schemas.microsoft.com/winfx/2006/xaml/presentation}"


def relative_luminance(color):
    def linear(offset):
        value = int(color[offset:offset + 2], 16) / 255
        return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4

    return sum(linear(offset) * weight for offset, weight in ((1, 0.2126), (3, 0.7152), (5, 0.0722)))


class ReleaseQualityTests(unittest.TestCase):
    def test_management_contact_fields_use_inline_validation_and_placeholders(self):
        feedback = "{clr-namespace:SistemaRocaMaya.Views}FieldFeedback"
        forms = {
            "CustomerEditForm.xaml": ("Juan Pérez", 1),
            "SupplierFields.xaml": ("Juan Pérez", 1),
            "ProductEditForm.xaml": ("coca cola 100 ml", 0),
            "SettingsView.xaml": ("Juan Pérez", 1),
        }
        for filename, (name, phones) in forms.items():
            view = Xml.parse(VIEWS / filename).getroot()
            fields = [node for node in view.iter(feedback)]
            self.assertEqual([node.get("Placeholder") for node in fields if node.get("Rule") == "Name"],
                             [name], filename)
            self.assertEqual([node.get("Placeholder") for node in fields if node.get("Rule") == "Phone"],
                             ["00000000"] * phones, filename)

    def test_settings_user_tab_offers_only_current_account_password_change(self):
        settings = Xml.parse(VIEWS / "SettingsView.xaml").getroot()
        user = next(tab for tab in settings.iter(WPF + "TabItem") if tab.get("Header") == "Usuario")
        self.assertFalse(list(user.iter(WPF + "DataGrid")))
        self.assertTrue(any(label.get("Text") == "{Binding CurrentUsername}" for label in user.iter(WPF + "TextBlock")))
        self.assertEqual([button.get("Content") for button in user.iter(WPF + "Button")],
                         ["Cambiar contraseña", "Mostrar", "Confirmar", "Cancelar"])
        editable, = user.iter(WPF + "PasswordBox")
        self.assertIsNone(editable.get("Password"))
        self.assertEqual(next(user.iter(WPF + "TextBox")).get("Visibility"), "Collapsed")

    def test_product_amounts_precede_supplier_and_both_purchase_forms_show_price_errors(self):
        xaml_name = "{http://schemas.microsoft.com/winfx/2006/xaml}Name"
        feedback = "{clr-namespace:SistemaRocaMaya.Views}FieldFeedback"
        product = Xml.parse(VIEWS / "ProductEditForm.xaml").getroot()
        names = [node.get(xaml_name) for node in product.iter()]
        self.assertLess(names.index("PriceInput"), names.index("SupplierPicker"))
        self.assertLess(names.index("SupplierPicker"), names.index("SupplierDetails"))
        for filename in ("ProductEditForm.xaml", "PurchasesView.xaml"):
            view = Xml.parse(VIEWS / filename).getroot()
            amounts = [field for field in view.iter(feedback) if field.get(xaml_name) in {"CostFeedback", "PriceFeedback"}]
            self.assertEqual([field.get("Placeholder") for field in amounts], ["0.00", "0.00"], filename)

    def test_search_fields_apply_on_text_change_without_search_or_refresh_buttons(self):
        search_fields = []
        for path in VIEWS.glob("*.xaml"):
            view = Xml.parse(path).getroot()
            for button in view.iter(WPF + "Button"):
                label = button.get("Content", "").lower()
                self.assertFalse(label.startswith(("buscar", "actualizar")), path.name)
            for field in view.iter(WPF + "TextBox"):
                binding = field.get("Text", "")
                if "SearchText" in binding:
                    self.assertIn("UpdateSourceTrigger=PropertyChanged", binding, path.name)
                    self.assertNotIn("Delay", binding, path.name)
                    self.assertIsNone(field.find(WPF + "TextBox.InputBindings"), path.name)
                    search_fields.append(path.name)
        self.assertCountEqual(search_fields, ["CatalogSearch.xaml", "PosView.xaml"])

    def test_purchases_uses_one_history_table_and_an_inline_supplier_form(self):
        purchases = Xml.parse(VIEWS / "PurchasesView.xaml").getroot()
        history = next(tab for tab in purchases.iter(WPF + "TabItem") if tab.get("Header") == "Historial de compras")
        self.assertFalse(list(history.iter(WPF + "TabControl")))
        self.assertEqual([node.get("ItemsSource") for node in history.iter(WPF + "ComboBox")],
                         ["{Binding ReportSuppliers}", "{Binding ReportProducts}"])
        self.assertEqual([node.get("SelectedDate") for node in history.iter(WPF + "DatePicker")],
                         ["{Binding ReportStartDate}", "{Binding ReportEndDate}"])
        self.assertEqual([node.get("Content") for node in history.iter(WPF + "Button")], ["Exportar PDF", "Imprimir"])
        table, = history.iter(WPF + "DataGrid")
        self.assertEqual(table.get("IsReadOnly"), "True")
        self.assertEqual(table.get("CanUserSortColumns"), "False")
        self.assertIsNone(table.find(WPF + "DataGrid.GroupStyle"))
        self.assertEqual(table.get("ScrollViewer.HorizontalScrollBarVisibility"), "Auto")
        columns = list(table.find(WPF + "DataGrid.Columns"))
        self.assertIn("HH:mm:ss", columns[0].get("Binding"))
        self.assertTrue(all(column.get("Width").endswith("*") for column in columns))
        self.assertTrue(all(column.get("MinWidth") for column in columns))

        suppliers = Xml.parse(VIEWS / "SuppliersView.xaml").getroot()
        for view in (purchases, suppliers):
            self.assertNotIn("Ver productos", [node.get("Content") for node in view.iter(WPF + "Button")])
        self.assertFalse(list(suppliers.iter(WPF + "DataGrid")))
        supplier_panel = next(node for node in suppliers.iter(WPF + "Grid") if node.get("Grid.Column") == "1")
        editor = supplier_panel.find(WPF + "DockPanel")
        card = supplier_panel.find("{clr-namespace:SistemaRocaMaya.Views}SaveConfirmationCard")
        self.assertEqual(card.get("Grid.Row"), "1")
        self.assertEqual([node.get("Content") for node in editor.iter(WPF + "Button")], ["Guardar"])

    def test_accounting_keeps_report_filters_actions_and_tables(self):
        view = Xml.parse(VIEWS / "AccountingView.xaml").getroot()
        self.assertCountEqual([node.get("SelectedDate") for node in view.iter(WPF + "DatePicker")],
                              ["{Binding StartDate}", "{Binding EndDate}"])
        self.assertCountEqual([node.get("Command") for node in view.iter(WPF + "Button") if node.get("Command")],
                              ["{Binding ExportCommand}", "{Binding PrintCommand}"])
        accounts = next(node for node in view.iter(WPF + "ListBox") if node.get("ItemsSource") == "{Binding LedgerAccounts}")
        self.assertEqual(accounts.get("SelectedItem"), "{Binding SelectedAccount}")
        self.assertCountEqual(
            [node.get("AutomationProperties.Name") for node in view.iter(WPF + "ComboBox")], ["Mes", "Año"])
        expected_columns = {
            "{Binding JournalEntries}": ["Hora", "Asiento", "Factura", "Cuenta", "Concepto", "Abonado", "Acreditado"],
            "{Binding LedgerEntries}": ["Fecha", "Asiento", "Concepto", "Abonado", "Acreditado"],
        }
        self.assertEqual({
            table.get("ItemsSource"): [column.get("Header") for column in table.iter()
                                      if column.tag in (WPF + "DataGridTextColumn", WPF + "DataGridTemplateColumn")]
            for table in view.iter(WPF + "DataGrid")
        }, expected_columns)
        self.assertIn("{Binding JournalDays}", [node.get("ItemsSource") for node in view.iter(WPF + "ListBox")])
        self.assertIn("{Binding ManagementIndicators}", [node.get("ItemsSource") for node in view.iter(WPF + "TabControl")])
        self.assertCountEqual([node.get("ItemsSource") for node in view.iter(WPF + "ItemsControl")
                               if node.get("ItemsSource") != "{Binding Lines}"],
                              ["{Binding IncomeLines}", "{Binding AssetLines}", "{Binding LiabilityLines}"])

    def test_product_kardex_groups_movement_columns_without_date_filters(self):
        view = Xml.parse(VIEWS / "InventoryView.xaml")
        panel = next(node for node in view.iter(WPF + "DockPanel")
                     if any(child.get("Content") == "Hojas de Kardex" for child in node))
        content = next(node for node in panel.iter(WPF + "ContentControl") if node.get("ContentTemplate"))
        key = content.get("ContentTemplate").removeprefix("{StaticResource ").removesuffix("}")
        template = next(node for node in view.iter(WPF + "DataTemplate")
                        if node.get("{http://schemas.microsoft.com/winfx/2006/xaml}Key") == key)
        self.assertEqual(list(template.iter(WPF + "DatePicker")), [])
        groups = []
        for header in template.iter(WPF + "DataGridTemplateColumn.Header"):
            groups.append([label.get("Text") for label in header.iter(WPF + "TextBlock")])
        self.assertEqual(groups, [["Entradas", "Cantidad", "Costo", "Total"],
                                  ["Salidas", "Cantidad", "Costo unit.", "Total"],
                                  ["Existencias", "Cantidad", "Costo unit.", "Total"]])
        xaml_key = "{http://schemas.microsoft.com/winfx/2006/xaml}Key"
        styles = {node.get(xaml_key): node for node in view.iter(WPF + "Style") if node.get(xaml_key)}
        grouped_columns = [column for column in template.iter(WPF + "DataGridTemplateColumn") if column.get("HeaderStyle")]
        backgrounds = []
        for column in grouped_columns:
            key = column.get("HeaderStyle").removeprefix("{StaticResource ").removesuffix("}")
            background = next(setter.get("Value") for setter in styles[key] if setter.get("Property") == "Background")
            backgrounds.append(background)
            self.assertNotIn("TargetNullValue", Xml.tostring(column, encoding="unicode"))
        self.assertEqual(len(set(backgrounds)), 3)
        self.assertEqual(next(template.iter(WPF + "DataGrid")).get("IsReadOnly"), "True")
        self.assertEqual(list(template.iter(WPF + "Button")), [])
        picker = next(panel.iter(WPF + "ComboBox"))
        self.assertEqual(picker.get("IsEditable"), "True")
        self.assertEqual(picker.get("IsTextSearchEnabled"), "True")
        self.assertEqual(picker.get("SelectionChanged"), "Product_SelectionChanged")
        self.assertCountEqual([node.get("Command") for node in panel.iter(WPF + "Button")],
                              ["{Binding ExportKardexCommand}", "{Binding PrintKardexCommand}"])

    def test_customer_cards_keep_type_identity_and_phone(self):
        view = Xml.parse(VIEWS / "CustomersView.xaml")
        customers = next(node for node in view.iter(WPF + "ListBox") if node.get("ItemsSource") == "{Binding Customers}")
        self.assertCountEqual([node.get("Text", "").split(",")[0].removesuffix("}") for node in customers.iter(WPF + "TextBlock")],
                              ["{Binding Nombre", "{Binding ClienteID", "{Binding TipoCliente", "{Binding Identificacion", "{Binding Telefono"])
        self.assertIsNone(view.find(".//" + WPF + "TabControl"))

    def test_customer_and_product_catalogs_host_their_editors(self):
        view_namespace = "{clr-namespace:SistemaRocaMaya.Views}"
        customers = Xml.parse(VIEWS / "CustomersView.xaml")
        customer_editor, = customers.iter(view_namespace + "CustomerEditForm")
        self.assertEqual(customer_editor.get("Visibility"), "Collapsed")
        customer_dialog = Xml.parse(VIEWS / "CustomerEditWindow.xaml").getroot()
        self.assertEqual(customer_dialog.tag, WPF + "Window")
        self.assertIsNotNone(customer_dialog.find(view_namespace + "CustomerEditForm"))

        inventory = Xml.parse(VIEWS / "InventoryView.xaml").getroot()
        catalog = next(node for node in inventory.iter(WPF + "DockPanel")
                       if any(child.get("Content") == "Productos" for child in node))
        editor = next(catalog.iter(view_namespace + "ProductEditForm"))
        self.assertEqual(editor.get("Visibility"), "Collapsed")
        customer_panel = next(node for node in customers.iter(WPF + "Grid") if customer_editor in list(node))
        product_panel = next(node for node in catalog.iter(WPF + "Grid") if editor in list(node))
        for panel in (customer_panel, product_panel):
            self.assertEqual(panel.get("Grid.Column"), "1")
            self.assertEqual(panel.find(view_namespace + "SaveConfirmationCard").get("Grid.Row"), "1")
        customer_grid = next(node for node in customers.iter(WPF + "Grid") if customer_panel in list(node))
        product_grid = next(node for node in catalog.iter(WPF + "Grid") if product_panel in list(node))
        columns = WPF + "Grid.ColumnDefinitions"
        self.assertEqual([column.get("Width") for column in customer_grid.find(columns)], ["2*", "3*"])
        self.assertEqual([column.get("Width") for column in product_grid.find(columns)], ["2*", "3*"])
        for grid, label, handler in [(customer_grid, "+ Agregar cliente", "Customer_SelectionChanged"),
                                     (product_grid, "+ Agregar producto", "CatalogProduct_SelectionChanged")]:
            search, add, cards = grid.find(WPF + "DockPanel")
            self.assertEqual(search.tag, view_namespace + "CatalogSearch")
            self.assertEqual(search.get("DockPanel.Dock"), "Top")
            self.assertEqual(add.get("DockPanel.Dock"), "Bottom")
            self.assertEqual(add.get("Content"), label)
            self.assertEqual(cards.get("SelectionChanged"), handler)
            self.assertIsNone(cards.find(".//" + WPF + "Button"))
        self.assertFalse(any(node.get("ContentTemplate") == "{StaticResource ProductKardex}"
                             for node in catalog.iter(WPF + "ContentControl")))
        product_dialog = Xml.parse(VIEWS / "ProductEditWindow.xaml").getroot()
        self.assertIsNotNone(product_dialog.find(view_namespace + "ProductEditForm"))

    def test_brand_assets_match_approved_origins(self):
        branding = SOURCE.parent / "Branding"
        self.assertEqual((ASSETS / "ConsulfarmaRocaMaya_Icon.ico").read_bytes(),
                         (branding / "ConsulfarmaRocaMaya_Icon.ico").read_bytes())

        original = Xml.parse(branding / "ReportWordmark.svg").getroot()
        current = Xml.parse(ASSETS / "ReportWordmark.svg").getroot()
        self.assertEqual(current.get("viewBox"), original.get("viewBox"))
        self.assertEqual([node.get("d") for node in current], [node.get("d") for node in original])

        # Geometrías WPF de la línea base aprobada, independientemente del tema aplicado.
        logo = Xml.parse(ASSETS / "RocaMayaLogo.xaml")
        wordmark = Xml.parse(ASSETS / "ReportPresentation.xaml")
        logo_geometry = [node.text.strip() for node in logo.iter(WPF + "Geometry")]
        wordmark_geometry = [node.get("Geometry") for node in wordmark.iter(WPF + "GeometryDrawing")]
        self.assertEqual(hashlib.sha256("\n".join(logo_geometry).encode()).hexdigest(),
                         "81d1c1696c72b1f5bf439bef67305fbef79b3c6b822ac954539e0754195d17c1")
        self.assertEqual(hashlib.sha256("\n".join(wordmark_geometry).encode()).hexdigest(),
                         "1149b66efc2acf1d4cd9066d55ba7c3b7515480f1289a60a691ccc520546d8ce")

    def test_contrast_of_document_and_interface_pairs(self):
        tokens = read_tokens(SOURCE)
        text_pairs = [
            ("Color.Text.Primary", "Color.Surface.Page"),
            ("Color.Text.Placeholder", "Color.Surface.Default"),
            ("Color.Text.Inverse", "Color.Brand.Navigation"),
            ("Color.Brand.Primary", "Color.Action.Primary.Pressed"),
            ("Report.HeaderForeground", "Report.HeaderBackground"),
            ("Report.Table.HeaderForeground", "Report.Table.HeaderBackground"),
        ] + [(f"Color.Status.{status}.Foreground", f"Color.Status.{status}.Soft")
             for status in ("Success", "Error", "Warning", "Info", "Neutral")]
        non_text_pairs = [
            ("Color.Border.Control", "Color.Surface.Default"),
            ("Color.Border.Focus", "Color.Surface.Default"),
            ("Color.Selection.Indicator", "Color.Selection.Background"),
            ("Color.Brand.Bright", "Color.Action.Primary.Hover"),
        ]
        for pairs, threshold in ((text_pairs, "NormalTextContrast"),
                                 (non_text_pairs, "EssentialNonTextContrast")):
            for foreground, background in pairs:
                with self.subTest(foreground=foreground, background=background):
                    light, dark = sorted((relative_luminance(tokens[foreground]),
                                          relative_luminance(tokens[background])), reverse=True)
                    self.assertGreaterEqual((light + 0.05) / (dark + 0.05), float(tokens[f"Quality.{threshold}"]))

    def test_credit_cards_show_product_codes_and_one_payment_history(self):
        view = Xml.parse(VIEWS / "CreditsView.xaml").getroot()
        cards = next(node for node in view.iter(WPF + "ItemsControl")
                     if node.get("ItemsSource") == "{Binding CustomerInvoices}")
        tables = {grid.get("ItemsSource"): list(grid.iter(WPF + "DataGridTextColumn"))
                  for grid in cards.iter(WPF + "DataGrid")}
        self.assertEqual([col.get("Header") for col in tables["{Binding Productos}"]],
                         ["Producto", "Código", "Cantidad", "Precio", "Total"])
        self.assertIn("DataContext.Credito.CreditoCodigo", tables["{Binding Productos}"][1].get("Binding"))
        self.assertEqual([col.get("Header") for col in tables["{Binding Abonos}"]],
                         ["Fecha", "Monto capital", "Interés"])
        self.assertEqual([node.get("Header") for node in cards.iter(WPF + "Expander")], ["Abonos registrados"])
        fields = [node.get("Text", "") for node in cards.iter(WPF + "TextBlock")]
        self.assertIn("{Binding EstadoPago}", fields)
        self.assertFalse(any("TotalAbonado" in field or "Saldo" in field for field in fields))

    def test_aging_shows_matching_charts_and_customer_lists_without_filters(self):
        view = Xml.parse(VIEWS / "CreditsView.xaml").getroot()
        aging_tab = next(node for node in view.iter(WPF + "TabItem")
                         if node.get("Header") == "Antigüedad de saldos")
        section = next(iter(aging_tab))
        toolbar = next(node for node in section if node.tag == WPF + "Grid")
        self.assertCountEqual(
            [node.get("Command") for node in toolbar.iter(WPF + "Button")],
            ["{Binding ExportAgingReportCommand}", "{Binding PrintAgingReportCommand}"],
        )
        self.assertIn("{Binding AgingCutoffText}", [node.get("Text") for node in toolbar.iter(WPF + "TextBlock")])
        for control in ("ComboBox", "DatePicker", "TextBox", "DataGrid"):
            self.assertFalse(list(aging_tab.iter(WPF + control)), control)

        scroll = section.find(WPF + "ScrollViewer")
        self.assertEqual(scroll.get("VerticalScrollBarVisibility"), "Auto")
        panels = list(scroll.find(WPF + "Grid").findall(WPF + "Border"))
        self.assertEqual(len(panels), 2)
        plot_tag = "{clr-namespace:ScottPlot.WPF;assembly=ScottPlot.WPF}WpfPlot"
        for panel, ranking in zip(panels, ("Balance", "Overdue")):
            chart, = panel.iter(plot_tag)
            customers, = panel.iter(WPF + "ItemsControl")
            self.assertEqual(chart.get("DataContext"), f"{{Binding {ranking}Chart}}")
            self.assertEqual(customers.get("ItemsSource"), f"{{Binding {ranking}Bars}}")
            self.assertEqual(customers.get("ItemTemplate"), "{StaticResource AgingCustomerRow}")

        key = "{http://schemas.microsoft.com/winfx/2006/xaml}Key"
        row = next(node for node in view.iter(WPF + "DataTemplate") if node.get(key) == "AgingCustomerRow")
        button, = row.iter(WPF + "Button")
        self.assertEqual(button.get("Click"), "AgingDetails_Click")
        self.assertEqual(button.get("Content"), "Ver movimientos")
        self.assertFalse(any(" · " in value for node in aging_tab.iter() for value in node.attrib.values()))
