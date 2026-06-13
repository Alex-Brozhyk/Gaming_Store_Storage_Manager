using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using FinaleProject.Services;

namespace FinaleProject.Views;

public partial class OrderDetailsWindow : Window
{
    private static readonly Dictionary<string, string> StatusMap = new()
    {
        ["pending"]   = "Очікує підтвердження",
        ["confirmed"] = "Підтверджено",
        ["completed"] = "Виконано",
        ["cancelled"] = "Скасовано",
        ["returned"]  = "Повернено",
    };

    private static readonly Dictionary<string, string> StatusColors = new()
    {
        ["pending"]   = "#f57c00",
        ["confirmed"] = "#1976d2",
        ["completed"] = "#388e3c",
        ["cancelled"] = "#d32f2f",
        ["returned"]  = "#7b1fa2",
    };

    public OrderDetailsWindow()
    {
        InitializeComponent();
    }

    public void LoadOrder(OrderRow order)
    {
        Title = $"Замовлення #{order.Id}";
        OrderTitle.Text = $"Замовлення #{order.Id}";

        var statusText = StatusMap.TryGetValue(order.Status, out var s) ? s : order.Status;
        var statusColor = StatusColors.TryGetValue(order.Status, out var c) ? c : "#607d8b";
        StatusBannerText.Text = $"Статус: {statusText}";
        StatusBanner.Background = SolidColorBrush.Parse(statusColor);

        CustomerNameLabel.Text = order.CustomerName;
        CustomerEmailLabel.Text = string.IsNullOrEmpty(order.Email) ? "—" : order.Email;
        CustomerPhoneLabel.Text = DatabaseService.Instance.GetCustomerPhone(order.Id);
        OrderDateLabel.Text = order.OrderDate;
        OrderTotalLabel.Text = $"{order.Total:F2} ₴";

        var items = DatabaseService.Instance.GetOrderItems(order.Id);
        ItemsGrid.ItemsSource = new ObservableCollection<OrderItemRow>(items);
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
