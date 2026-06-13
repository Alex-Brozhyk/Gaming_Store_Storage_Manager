using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using FinaleProject.Services;

namespace FinaleProject.Views;

public partial class ProductDetailsWindow : Window
{
    public ProductDetailsWindow()
    {
        InitializeComponent();
    }

    public void LoadProduct(ProductRow product)
    {
        Title = $"Деталі — {product.Name}";
        ProductTitle.Text = product.Name;
        StatusLabel.Text = product.IsActive ? "● Активний" : "● Знятий з продажу";
        StatusLabel.Foreground = product.IsActive ? Brushes.LightGreen : Brushes.LightCoral;

        PriceLabel.Text = $"{product.Price:F2} ₴";
        FinalPriceLabel.Text = $"{product.FinalPrice:F2} ₴";
        DiscountLabel.Text = product.DiscountPercent > 0 ? $"{product.DiscountPercent}%" : "Без знижки";
        StockLabel.Text = product.StockQuantity > 0 ? $"{product.StockQuantity} шт." : "Немає на складі";
        ManufacturerLabel.Text = string.IsNullOrEmpty(product.ManufacturerName) ? "—" : product.ManufacturerName;
        CategoryLabel.Text = string.IsNullOrEmpty(product.CategoryName) ? "—" : product.CategoryName;

        if (string.IsNullOrEmpty(product.ProductType)) return;
        if (!ProductSpecsConfig.Config.TryGetValue(product.ProductType, out var tableSpecs)) return;

        var allSpecs = DatabaseService.Instance.GetAllSpecs(product.Id, product.ProductType);
        if (allSpecs.Count == 0) return;

        SpecsSeparator.IsVisible = true;
        SpecsTitle.IsVisible = true;
        SpecsPanel.Children.Clear();

        foreach (var tableSpec in tableSpecs)
        {
            if (tableSpecs.Count > 1)
            {
                SpecsPanel.Children.Add(new TextBlock
                {
                    Text = GetTableLabel(tableSpec.TableName),
                    FontWeight = FontWeight.Bold,
                    FontSize = 12,
                    Margin = new Avalonia.Thickness(0, 10, 0, 6)
                });
            }

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            int row = 0, col = 0;

            foreach (var field in tableSpec.Fields)
            {
                if (!allSpecs.TryGetValue(field.DbColumn, out var rawVal)) continue;
                var displayVal = FormatValue(field.InputType, rawVal);

                if (col == 0)
                    grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

                var panel = new StackPanel { Margin = new Avalonia.Thickness(0, 0, 8, 0) };
                panel.Children.Add(new TextBlock
                {
                    Text = field.Label,
                    FontSize = 11,
                    Foreground = Brushes.Gray,
                    Margin = new Avalonia.Thickness(0, 4, 0, 2)
                });
                panel.Children.Add(new TextBlock
                {
                    Text = displayVal,
                    FontSize = 14,
                    TextWrapping = TextWrapping.Wrap
                });

                Grid.SetRow(panel, row);
                Grid.SetColumn(panel, col);
                grid.Children.Add(panel);

                col++;
                if (col > 1) { col = 0; row++; }
            }

            SpecsPanel.Children.Add(grid);
        }
    }

    private static string GetTableLabel(string tableName) => tableName switch
    {
        "hardware_specs" => "── Залізо",
        "display_specs" => "── Екран",
        "built_in_keyboard_specs" => "── Клавіатура",
        "battery_specs" => "── Батарея",
        "monitor_specs" => "── Монітор (додатково)",
        _ => "── " + tableName
    };

    private static string FormatValue(string inputType, string val)
    {
        if (string.IsNullOrEmpty(val)) return "—";
        if (inputType == "bool") return val == "1" ? "Так" : "Ні";
        return val;
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
