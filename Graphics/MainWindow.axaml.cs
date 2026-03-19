using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Diagnostics;  // Добавь этот using для открытия ссылок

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
    
   
    private void OpenCatVideo_Click(object? sender, RoutedEventArgs e)
    {
        string url = "https://youtube.com/shorts/52nTYtDRXIo";
        
        try
        {
            // Пробуем открыть ссылку
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            if (InputTextBox != null)
            {
                InputTextBox.Text = "Не удалось открыть ссылку :(";
            }
        }
    }
}