using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FinaleProject.Services;

namespace FinaleProject.Views;

public class OrderRow
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string OrderDate { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal Total { get; set; }

    private static readonly Dictionary<string, string> StatusMap = new()
    {
        ["pending"]   = "Очікує підтвердження",
        ["confirmed"] = "Підтверджено",
        ["completed"] = "Виконано",
        ["cancelled"] = "Скасовано",
        ["returned"]  = "Повернено",
    };
    public string StatusDisplay => StatusMap.TryGetValue(Status, out var s) ? s : Status;
}

public partial class OrdersView : UserControl
{
    private ObservableCollection<OrderRow> _allOrders = new();
    private readonly OrderService _orderService = new();

    private static readonly Dictionary<string, string> FilterToDb = new()
    {
        ["Усі статуси"]            = "",
        ["Очікує підтвердження"]   = "pending",
        ["Підтверджено"]           = "confirmed",
        ["Виконано"]               = "completed",
        ["Скасовано"]              = "cancelled",
        ["Повернено"]              = "returned",
    };

    public OrdersView()
    {
        InitializeComponent();
        StatusFilter.ItemsSource = FilterToDb.Keys.ToArray();
        StatusFilter.SelectedIndex = 0;
        OrdersGrid.ItemsSource = _allOrders;
    }

    public void LoadOrders(ObservableCollection<OrderRow> orders)
    {
        _allOrders = orders;
        ApplyFilters();
    }

    public void RefreshFromDb()
    {
        var orders = DatabaseService.Instance.GetOrders();
        _allOrders = new ObservableCollection<OrderRow>(
            orders.Select(o => new OrderRow
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                Email = o.CustomerEmail,
                OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                Status = o.Status,
                Total = o.TotalAmount
            }));
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var search = SearchBox.Text?.ToLower() ?? "";
        var selectedFilter = StatusFilter.SelectedItem as string ?? "";
        FilterToDb.TryGetValue(selectedFilter, out var dbStatus);

        var result = _allOrders.Where(o =>
        {
            if (!string.IsNullOrEmpty(search) &&
                !o.CustomerName.ToLower().Contains(search) &&
                !o.Email.ToLower().Contains(search)) return false;
            if (!string.IsNullOrEmpty(dbStatus) && o.Status != dbStatus) return false;
            return true;
        });

        OrdersGrid.ItemsSource = new ObservableCollection<OrderRow>(result);
        UpdateCancelButton();
    }

    private void UpdateCancelButton()
    {
        var selected = OrdersGrid.SelectedItem as OrderRow;
        CancelOrderButton.IsEnabled = selected?.Status == "pending";
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => ApplyFilters();
    private void StatusFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void OrdersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e) => UpdateCancelButton();

    private void ViewOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderRow selected) return;
        var win = new OrderDetailsWindow();
        win.LoadOrder(selected);
        win.ShowDialog((Window)this.VisualRoot!);
    }

    private async void CancelOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderRow selected) return;
        if (selected.Status != "pending") return;

        var dialog = new ConfirmDialog("Скасувати замовлення? Товари повернуться на склад.");
        var result = await dialog.ShowDialog<bool>((Window)this.VisualRoot!);
        if (!result) return;

        var (success, error) = _orderService.CancelOrder(selected.Id);
        if (success)
        {
            RefreshFromDb();
            MainWindow.Current?.RefreshProducts();
        }
        else
        {
            var msg = new MessageDialog($"Помилка: {error}");
            await msg.ShowDialog((Window)this.VisualRoot!);
        }
    }
}
