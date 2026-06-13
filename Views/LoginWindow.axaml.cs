using Avalonia.Controls;
using Avalonia.Interactivity;
using FinaleProject.Services;

namespace FinaleProject.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void Connect_Click(object? sender, RoutedEventArgs e)
    {
        ErrorLabel.IsVisible = false;
        ConnectButton.IsEnabled = false;
        ConnectButton.Content = "Підключення...";

        var server = ServerBox.Text?.Trim() ?? "localhost";
        var port = PortBox.Text?.Trim() ?? "3306";
        var database = DatabaseBox.Text?.Trim() ?? "gaming_store";
        var user = UserBox.Text?.Trim() ?? "root";
        var password = PasswordBox.Text ?? "";

        var connectionString = $"Server={server};Port={port};Database={database};User={user};Password={password};";

        var (success, error) = DatabaseService.Instance.Initialize(connectionString);

        if (success)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
        else
        {
            ErrorLabel.Text = $"Помилка підключення: {error}";
            ErrorLabel.IsVisible = true;
            ConnectButton.IsEnabled = true;
            ConnectButton.Content = "Підключитись";
        }
    }
}
