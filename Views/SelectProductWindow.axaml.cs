using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using FinaleProject.Services;

namespace FinaleProject.Views;

public partial class SelectProductWindow : Window
{
    public Action<OrderItemRow>? OnProductSelected;

    private ObservableCollection<ProductRow> _allProducts = new();
    private ObservableCollection<ProductRow> _filtered = new();
    private CancellationTokenSource? _successCts;

    public SelectProductWindow()
    {
        InitializeComponent();
        LoadProducts();
    }

    private void LoadProducts()
    {
        var db = DatabaseService.Instance;
        var products = db.GetProducts(includeInactive: false);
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

        var categories = _allProducts
            .Select(p => p.CategoryName)
            .Distinct()
            .OrderBy(c => c)
            .Prepend("Усі категорії")
            .ToList();

        CategoryFilter.ItemsSource = categories;
        CategoryFilter.SelectedIndex = 0;

        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var search = SearchBox.Text?.ToLower() ?? "";
        var category = CategoryFilter.SelectedItem as string;

        _filtered = new ObservableCollection<ProductRow>(
            _allProducts.Where(p =>
            {
                if (!string.IsNullOrEmpty(search) && !p.Name.ToLower().Contains(search)) return false;
                if (!string.IsNullOrEmpty(category) && category != "Усі категорії" && p.CategoryName != category) return false;
                return true;
            }));

        ProductsGrid.ItemsSource = _filtered;
    }

    private async void AddToOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not ProductRow selected) return;
        if (!int.TryParse(QuantityBox.Text, out int qty) || qty <= 0)
        {
            QuantityBox.Text = "1";
            return;
        }

        var item = new OrderItemRow
        {
            ProductId = selected.Id,
            ProductName = selected.Name,
            UnitPrice = selected.FinalPrice,
            Quantity = qty
        };

        OnProductSelected?.Invoke(item);
        await ShowSuccessMessage();
    }

    public async Task<bool> AskDuplicate()
    {
        var dialog = new ConfirmDialog("Увага! Цей товар вже присутній в замовленні. Додати повторно?");
        return await dialog.ShowDialog<bool>(this);
    }

    private async Task ShowSuccessMessage()
    {
        _successCts?.Cancel();
        _successCts = new CancellationTokenSource();
        var token = _successCts.Token;

        SuccessLabel.IsVisible = true;

        try
        {
            await Task.Delay(3000, token);
            if (!token.IsCancellationRequested)
                SuccessLabel.IsVisible = false;
        }
        catch (TaskCanceledException) { }
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => ApplyFilters();
    private void CategoryFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
