using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Graphics;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Action1_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Действие 1 выполнено!";
    }

    private void Action2_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Действие 2 выполнено!";
    }

    private void ToggleBoom_Click(object? sender, RoutedEventArgs e)
    {
        BoomText.IsVisible = !BoomText.IsVisible;
    }

    private void ToggleMessage_Click(object? sender, RoutedEventArgs e)
    {
        MessageText.IsVisible = !MessageText.IsVisible;
    }
}
