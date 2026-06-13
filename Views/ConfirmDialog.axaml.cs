using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FinaleProject.Views;

public partial class ConfirmDialog : Window
{
    public ConfirmDialog()
    {
        InitializeComponent();
        MessageText.Text = "Ви впевнені? (Ця дія є зворотньою)";
    }

    public ConfirmDialog(string message)
    {
        InitializeComponent();
        MessageText.Text = message;
    }

    private void Yes_Click(object? sender, RoutedEventArgs e) => Close(true);

    private void No_Click(object? sender, RoutedEventArgs e) => Close(false);
}
