using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Graphics;

public partial class MainWindow : Window
{
    private bool _isFireworksVisible = false;
    private bool _isCountingDown = false;

    public MainWindow()
    {
        InitializeComponent();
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

    private void ToggleBoom_Click(object? sender, RoutedEventArgs e)
    {
        BoomText.IsVisible = !BoomText.IsVisible;
        
        // Скрываем салют, если он видим
        if (_isFireworksVisible)
        {
            FireworksText.IsVisible = false;
            _isFireworksVisible = false;
            _isCountingDown = false;
        }
    }

    private void ToggleMessage_Click(object? sender, RoutedEventArgs e)
    {
        MessageText.IsVisible = !MessageText.IsVisible;
        
        // Скрываем салют, если он видим
        if (_isFireworksVisible)
        {
            FireworksText.IsVisible = false;
            _isFireworksVisible = false;
            _isCountingDown = false;
        }
    }

    private async void Fireworks_Click(object? sender, RoutedEventArgs e)
    {
        if (_isFireworksVisible)
        {
            // Если салют уже виден - скрываем его
            FireworksText.IsVisible = false;
            _isFireworksVisible = false;
            _isCountingDown = false;
        }
        else
        {
            // Скрываем другие сообщения
            MessageText.IsVisible = false;
            BoomText.IsVisible = false;
            
            // Показываем отсчет
            _isCountingDown = true;
            
            // Отсчет 3 секунды
            for (int i = 3; i > 0; i--)
            {
                if (!_isCountingDown) return; // Проверяем, не отменили ли операцию
                
                FireworksText.Text = $"🎆 {i}...";
                FireworksText.IsVisible = true;
                await Task.Delay(1000);
            }
            
            // Проверяем, не была ли операция отменена во время отсчета
            if (_isCountingDown)
            {
                // Показываем салют
                FireworksText.Text = "🎆 САЛЮТ!!! 🎆";
                _isFireworksVisible = true;
                
                // Анимируем салют (мигание)
                for (int j = 0; j < 6; j++)
                {
                    if (!_isFireworksVisible) break;
                    
                    if (j % 2 == 0)
                        FireworksText.Foreground = Brushes.Gold;
                    else
                        FireworksText.Foreground = Brushes.OrangeRed;
                    
                    await Task.Delay(300);
                }
                
                // Возвращаем обычный цвет
                FireworksText.Foreground = Brushes.Orange;
            }
        }
    }
}