using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FinaleProject.Services;

namespace FinaleProject.Views;

public partial class EditProductWindow : Window
{
    private List<Models.Category> _categories = new();
    private readonly Dictionary<string, string> _specValues = new();
    private int _productId;
    private string _productType = "";

    public EditProductWindow()
    {
        InitializeComponent();
        _categories = DatabaseService.Instance.GetCategories();
        CategoryPicker.ItemsSource = _categories.ConvertAll(c => c.Name);
    }

    public void LoadProduct(ProductRow product)
    {
        _productId = product.Id;
        _productType = product.ProductType;

        NameBox.Text = product.Name;
        PriceBox.Text = product.Price.ToString();
        StockBox.Text = product.StockQuantity.ToString();
        DiscountBox.Text = product.DiscountPercent.ToString();
        ManufacturerBox.Text = product.ManufacturerName;

        var warranty = DatabaseService.Instance.GetWarrantyMonths(_productId);
        WarrantyBox.Text = warranty.ToString();

        var existingSpecs = DatabaseService.Instance.GetAllSpecs(_productId, _productType);

        CategoryPicker.SelectionChanged -= CategoryPicker_SelectionChanged;
        CategoryPicker.SelectedItem = product.CategoryName;
        CategoryPicker.SelectionChanged += CategoryPicker_SelectionChanged;

        RebuildSpecFields(existingSpecs);
    }

    private void CategoryPicker_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        RebuildSpecFields(new Dictionary<string, string>());
    }

    private void RebuildSpecFields(Dictionary<string, string> existingValues)
    {
        SpecificFields.Children.Clear();
        _specValues.Clear();

        if (CategoryPicker.SelectedItem is not string category) return;
        if (!ProductSpecsConfig.CategoryToType.TryGetValue(category, out var productType)) return;
        if (!ProductSpecsConfig.Config.TryGetValue(productType, out var tableSpecs)) return;

        _productType = productType;

        foreach (var tableSpec in tableSpecs)
        {
            if (tableSpecs.Count > 1)
            {
                SpecificFields.Children.Add(new TextBlock
                {
                    Text = GetTableLabel(tableSpec.TableName),
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    FontSize = 12,
                    Margin = new Avalonia.Thickness(0, 12, 0, 6)
                });
            }

            foreach (var field in tableSpec.Fields)
            {
                SpecificFields.Children.Add(new TextBlock
                {
                    Text = field.Label,
                    FontSize = 12,
                    Foreground = Avalonia.Media.Brushes.Gray,
                    Margin = new Avalonia.Thickness(0, 4, 0, 2)
                });

                existingValues.TryGetValue(field.DbColumn, out var currentVal);
                currentVal ??= field.Default;

                if (field.InputType == "bool")
                {
                    var cb = new CheckBox
                    {
                        Content = "Так",
                        IsChecked = currentVal == "1",
                        Margin = new Avalonia.Thickness(0, 0, 0, 6),
                        Tag = field.DbColumn
                    };
                    cb.IsCheckedChanged += (s, _) =>
                    {
                        if (s is CheckBox c && c.Tag is string col)
                            _specValues[col] = c.IsChecked == true ? "1" : "0";
                    };
                    _specValues[field.DbColumn] = currentVal;
                    SpecificFields.Children.Add(cb);
                }
                else
                {
                    var tb = new TextBox
                    {
                        Text = currentVal,
                        Watermark = field.Default,
                        Height = 30,
                        Margin = new Avalonia.Thickness(0, 0, 0, 6),
                        Tag = field.DbColumn
                    };
                    tb.TextChanged += (s, _) =>
                    {
                        if (s is TextBox t && t.Tag is string col)
                            _specValues[col] = t.Text ?? "";
                    };
                    _specValues[field.DbColumn] = currentVal;
                    SpecificFields.Children.Add(tb);
                }
            }
        }
    }

    private static string GetTableLabel(string tableName) => tableName switch
    {
        "hardware_specs"           => "── Залізо",
        "display_specs"            => "── Екран",
        "built_in_keyboard_specs"  => "── Клавіатура",
        "battery_specs"            => "── Батарея",
        "monitor_specs"            => "── Монітор (додатково)",
        _                          => "── " + tableName
    };

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        if (!decimal.TryParse(PriceBox.Text?.Replace(",", "."),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out decimal price)) return;
        if (!int.TryParse(StockBox.Text, out int stock)) return;
        if (!int.TryParse(DiscountBox.Text, out int discount)) discount = 0;
        if (!int.TryParse(WarrantyBox.Text, out int warranty)) warranty = 12;

        var selectedCategory = CategoryPicker.SelectedItem as string ?? "";
        var category = _categories.Find(c => c.Name == selectedCategory);
        if (category == null) return;

        var manufacturerName = ManufacturerBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(manufacturerName)) return;

        int manufacturerId = DatabaseService.Instance.GetOrCreateManufacturer(manufacturerName);
        DatabaseService.Instance.UpdateProduct(
            _productId, NameBox.Text, price, discount, stock, warranty,
            manufacturerId, category.Id);

        if (_specValues.Count > 0)
            DatabaseService.Instance.SaveAllSpecs(_productId, _productType, _specValues);

        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
