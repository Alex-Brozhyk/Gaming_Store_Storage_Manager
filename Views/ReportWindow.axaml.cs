using System.Collections;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FinaleProject.Views;

public partial class ReportWindow : Window
{
    public ReportWindow()
    {
        InitializeComponent();
    }

    public ReportWindow(string reportType, string dateFrom, string dateTo)
    {
        InitializeComponent();
        ReportTitle.Text = reportType;
        ReportPeriod.Text = (!string.IsNullOrWhiteSpace(dateFrom) || !string.IsNullOrWhiteSpace(dateTo))
            ? $"Період: {dateFrom} — {dateTo}"
            : "Період: весь час";
    }

    public void LoadData(object data)
    {
        if (data is IEnumerable enumerable)
            ReportGrid.ItemsSource = enumerable;
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
