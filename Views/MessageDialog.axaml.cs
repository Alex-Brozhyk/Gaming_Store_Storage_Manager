using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FinaleProject.Views;

public partial class MessageDialog : Window
{
    public MessageDialog()
    {
        InitializeComponent();
    }

    public MessageDialog(string message)
    {
        InitializeComponent();
        MessageText.Text = message;
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
