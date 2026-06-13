using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FinaleProject.Services;

namespace FinaleProject.Views;

public class ProductRow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int DiscountPercent { get; set; }
    public decimal FinalPrice { get; set; }
    public int StockQuantity { get; set; }
    public string CategoryName { get; set; } = "";
    public string ManufacturerName { get; set; } = "";
    public bool IsActive { get; set; }
    public string StatusText => IsActive ? "Активний" : "Знятий";
    public string ProductType { get; set; } = "";
}

public partial class ProductsView : UserControl
{
    private ObservableCollection<ProductRow> _allProducts = new();

    public ProductsView()
    {
        InitializeComponent();
        CategoryFilter.ItemsSource = new[] { "Усі категорії" };
        CategoryFilter.SelectedIndex = 0;
        ProductsGrid.ItemsSource = _allProducts;
    }

    public void LoadProducts(ObservableCollection<ProductRow> products, string[] categories)
    {
        _allProducts = products;
        CategoryFilter.ItemsSource = categories.Prepend("Усі категорії").ToArray();
        CategoryFilter.SelectedIndex = 0;
        ApplyFilters();
    }

    public void RefreshFromDb()
    {
        var db = DatabaseService.Instance;
        var products = db.GetProducts(includeInactive: true);
        var categories = db.GetCategoryNames().ToArray();
        _allProducts = new ObservableCollection<ProductRow>(
            products.Select(p => new ProductRow
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DiscountPercent = p.DiscountPercent,
                FinalPrice = p.FinalPrice,
                StockQuantity = p.StockQuantity,
                CategoryName = p.CategoryName,
                ManufacturerName = p.ManufacturerName,
                IsActive = p.IsActive,
                ProductType = (p as FinaleProject.Models.GenericProduct)?.ProductType ?? ""
            }));
        CategoryFilter.ItemsSource = categories.Prepend("Усі категорії").ToArray();
        CategoryFilter.SelectedIndex = 0;
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var search = SearchBox.Text?.ToLower() ?? "";
        var category = CategoryFilter.SelectedItem as string;
        var showInactive = ShowInactiveCheckBox.IsChecked == true;

        var result = _allProducts.Where(p =>
        {
            if (!showInactive && !p.IsActive) return false;
            if (!string.IsNullOrEmpty(search) && !p.Name.ToLower().Contains(search)) return false;
            if (!string.IsNullOrEmpty(category) && category != "Усі категорії" && p.CategoryName != category) return false;
            return true;
        });

        ProductsGrid.ItemsSource = new ObservableCollection<ProductRow>(result);
        UpdateToggleButton();
    }

    private void UpdateToggleButton()
    {
        var selected = ProductsGrid.SelectedItem as ProductRow;
        if (selected != null)
        {
            ToggleActiveButton.Content = selected.IsActive ? "Зняти з продажу" : "Повернути до продажу";
            ToggleActiveButton.Background = selected.IsActive
                ? Avalonia.Media.Brushes.LightCoral
                : Avalonia.Media.Brushes.LightGreen;
        }
        else
        {
            ToggleActiveButton.Content = "Зняти з продажу";
            ToggleActiveButton.Background = Avalonia.Media.Brushes.LightCoral;
        }
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => ApplyFilters();
    private void CategoryFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void ShowInactive_Changed(object? sender, RoutedEventArgs e) => ApplyFilters();
    private void ProductsGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e) => UpdateToggleButton();

    private async void AddProduct_Click(object? sender, RoutedEventArgs e)
    {
        var win = new AddProductWindow();
        var result = await win.ShowDialog<bool>((Window)this.VisualRoot!);
        if (result) RefreshFromDb();
    }

    private async void EditProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not ProductRow selected) return;
        var win = new EditProductWindow();
        win.LoadProduct(selected);
        var result = await win.ShowDialog<bool>((Window)this.VisualRoot!);
        if (result) RefreshFromDb();
    }

    private void ViewDetails_Click(object? sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not ProductRow selected) return;
        var win = new ProductDetailsWindow();
        win.LoadProduct(selected);
        win.ShowDialog((Window)this.VisualRoot!);
    }

    private async void ToggleActive_Click(object? sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not ProductRow selected) return;
        var message = selected.IsActive
            ? "Зняти товар з продажу? (Ця дія є зворотньою)"
            : "Повернути товар до продажу? (Ця дія є зворотньою)";
        var dialog = new ConfirmDialog(message);
        var result = await dialog.ShowDialog<bool>((Window)this.VisualRoot!);
        if (!result) return;
        DatabaseService.Instance.SetProductActive(selected.Id, !selected.IsActive);
        RefreshFromDb();
    }
}
