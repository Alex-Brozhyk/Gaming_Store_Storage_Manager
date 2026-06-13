using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FinaleProject.Services;

namespace FinaleProject.Views;

public class OrderItemRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Total => UnitPrice * Quantity;
}

public class ProductOption
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal FinalPrice { get; set; }
    public int StockQuantity { get; set; }
    public override string ToString() => Name;
}

public partial class CreateOrderView : UserControl
{
    private readonly ObservableCollection<OrderItemRow> _items = new();
    private readonly OrderService _orderService = new();
    private CancellationTokenSource? _bannerCts;

    public CreateOrderView()
    {
        InitializeComponent();
        ItemsGrid.ItemsSource = _items;
        UpdateTotal();
    }

    public void LoadProducts(ObservableCollection<ProductOption> products) { }

    private void UpdateTotal()
    {
        var total = _items.Sum(i => i.Total);
        TotalLabel.Text = $"Сума: {total:F2} ₴";
    }

    private void AddItem_Click(object? sender, RoutedEventArgs e)
    {
        var win = new SelectProductWindow();
        win.OnProductSelected = async (item) =>
        {
            var existing = _items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existing != null)
            {
                var confirmed = await win.AskDuplicate();
                if (!confirmed) return;
                var idx = _items.IndexOf(existing);
                _items[idx] = new OrderItemRow
                {
                    ProductId = existing.ProductId,
                    ProductName = existing.ProductName,
                    UnitPrice = existing.UnitPrice,
                    Quantity = existing.Quantity + item.Quantity
                };
            }
            else
            {
                _items.Add(item);
            }
            UpdateTotal();
        };
        win.ShowDialog((Window)this.VisualRoot!);
    }

    private void RemoveItem_Click(object? sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is not OrderItemRow selected) return;
        _items.Remove(selected);
        UpdateTotal();
    }

    private async void ClearForm_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new ConfirmDialog("Очистити форму? Всі введені дані буде втрачено.");
        var result = await dialog.ShowDialog<bool>((Window)this.VisualRoot!);
        if (!result) return;
        ClearForm();
    }

    private async void PlaceOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        if (!_items.Any()) return;

        var confirm = new ConfirmDialog("Ви впевнені що замовлення правильне?");
        var confirmed = await confirm.ShowDialog<bool>((Window)this.VisualRoot!);
        if (!confirmed) return;

        var items = _items.Select(i =>
            (i.ProductId, i.ProductName, i.UnitPrice, i.Quantity)).ToList();

        var (success, error) = _orderService.CreateOrder(
            NameBox.Text, EmailBox.Text ?? "", PhoneBox.Text ?? "", items);

        if (success)
        {
            ClearForm();
            await ShowSuccessBanner();
            MainWindow.Current?.RefreshOrders();
            MainWindow.Current?.RefreshProducts();
        }
        else
        {
            var msg = new MessageDialog($"Помилка: {error}");
            await msg.ShowDialog((Window)this.VisualRoot!);
        }
    }

    private void ClearForm()
    {
        NameBox.Text = "";
        PhoneBox.Text = "";
        EmailBox.Text = "";
        _items.Clear();
        UpdateTotal();
    }

    private async Task ShowSuccessBanner()
    {
        _bannerCts?.Cancel();
        _bannerCts = new CancellationTokenSource();
        var token = _bannerCts.Token;
        SuccessBanner.IsVisible = true;
        try
        {
            await Task.Delay(3000, token);
            if (!token.IsCancellationRequested)
                SuccessBanner.IsVisible = false;
        }
        catch (TaskCanceledException) { }
    }
}
