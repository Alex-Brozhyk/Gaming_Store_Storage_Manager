using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FinaleProject.Services;

namespace FinaleProject.Views;

public partial class ReportsView : UserControl
{
    public ReportsView()
    {
        InitializeComponent();
        ReportTypePicker.ItemsSource = new[]
        {
            "Залишки товарів",
            "Історія замовлень",
            "Рух товарів"
        };
        ReportTypePicker.SelectionChanged += (_, _) => UpdateDateState();
        UpdateDateState();
    }

    private void UpdateDateState()
    {
        var isStockReport = ReportTypePicker.SelectedItem as string == "Залишки товарів";

        DateFromPicker.IsEnabled = !isStockReport;
        DateToPicker.IsEnabled = !isStockReport;
        DateFromPicker.Opacity = isStockReport ? 0.4 : 1.0;
        DateToPicker.Opacity = isStockReport ? 0.4 : 1.0;

        DateHintLabel.Text = isStockReport
            ? "Для залишків товарів дати не застосовуються — завжди поточний стан складу"
            : ReportTypePicker.SelectedItem == null
                ? ""
                : "Якщо дати не вибрані — звіт за весь час";
    }

    private void GenerateReport_Click(object? sender, RoutedEventArgs e)
    {
        if (ReportTypePicker.SelectedItem is not string reportType) return;

        DateTime? from = null;
        DateTime? to = null;

        if (reportType != "Залишки товарів")
        {
            if (DateFromPicker.SelectedDate.HasValue)
                from = DateFromPicker.SelectedDate.Value.Date;

            if (DateToPicker.SelectedDate.HasValue)
                to = DateToPicker.SelectedDate.Value.Date.AddDays(1).AddSeconds(-1);

            if (from.HasValue && to.HasValue && from > to)
            {
                var msg = new MessageDialog("Дата 'Від' не може бути пізніше ніж дата 'До'.");
                msg.ShowDialog((Window)this.VisualRoot!);
                return;
            }
        }

        var db = DatabaseService.Instance;
        object data = reportType switch
        {
            "Залишки товарів"   => db.GetProducts(includeInactive: false),
            "Історія замовлень" => db.GetOrders(from, to),
            "Рух товарів"       => db.GetStockMovements(from, to),
            _                   => new object()
        };

        var fromStr = from.HasValue ? from.Value.ToString("yyyy-MM-dd") : "";
        var toStr   = to.HasValue
            ? DateToPicker.SelectedDate!.Value.Date.ToString("yyyy-MM-dd")
            : "";

        var window = new ReportWindow(reportType, fromStr, toStr);
        window.LoadData(data);
        window.ShowDialog((Window)this.VisualRoot!);
    }
}
