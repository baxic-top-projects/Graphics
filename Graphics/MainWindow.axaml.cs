using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Diagnostics;

namespace Graphics;

public partial class MainWindow : Window
{
    private int _counter = 0;
    public MainWindow()
    {
        InitializeComponent();
    }
    private void CounterButton_Click(object? sender, RoutedEventArgs e)
    {
        _counter++;
        CounterButton.Content = $"Счетчик: {_counter}";
    }
    private void AddTenButton_Click(object? sender, RoutedEventArgs e)
    {
        _counter += 10;
        CounterButton.Content = $"Счетчик: {_counter}";
    }
    private void ClearButton_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = string.Empty;
    }

    private void Action1_Click(object? sender, RoutedEventArgs e)
    {
        // Открываем сайт https://max.ru/ 3 раза подряд
        for (int i = 0; i < 3; i++)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://max.ru/",
                UseShellExecute = true
            });
        }
    }

    private void Action2_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Действие 2 выполнено!";
    }
    private void Action3_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Действие 3 выполнено!";
    }


    private void ToggleBoom_Click(object? sender, RoutedEventArgs e)
    {
        BoomText.IsVisible = !BoomText.IsVisible;
    }

    private void ToggleMessage_Click(object? sender, RoutedEventArgs e)
    {
        MessageText.IsVisible = !MessageText.IsVisible;
    }

    private void AboutButton_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Graphics — приложение на Avalonia UI\nВерсия: 1.0\nПлатформа: .NET";
    }
}
