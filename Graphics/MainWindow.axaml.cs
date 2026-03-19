using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Diagnostics;
using System;
using System.Threading.Tasks;

namespace Graphics;

public partial class MainWindow : Window
{
    private int _counter = 0;
    private decimal _currentValue = 0;
    private decimal _storedValue = 0;
    private string _currentOperator = "";
    private bool _newNumber = true;
    private bool _hasDecimal = false;
    
    // Добавленные поля для салюта
    private bool _isFireworksVisible = false;
    private bool _isCountingDown = false;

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
        _counter = 0;
        CounterButton.Content = $"Счетчик: {_counter}";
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
    }  private void Fireworks_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "салют!";
    }


    private void Action3_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Действие 3 выполнено!";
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

    // НОВЫЙ МЕТОД для кнопки Салют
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

    // Методы калькулятора
    private void CalculatorNumber_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            string number = button.Content?.ToString() ?? "0";
            
            if (_newNumber)
            {
                CalculatorDisplay.Text = number;
                _newNumber = false;
                _hasDecimal = false;
            }
            else
            {
                if (CalculatorDisplay.Text == "0" && number != "00")
                    CalculatorDisplay.Text = number;
                else
                    CalculatorDisplay.Text += number;
            }
            
            _currentValue = decimal.Parse(CalculatorDisplay.Text);
        }
    }

    private void CalculatorDecimal_Click(object? sender, RoutedEventArgs e)
    {
        if (!_hasDecimal)
        {
            if (_newNumber)
            {
                CalculatorDisplay.Text = "0.";
                _newNumber = false;
            }
            else if (!CalculatorDisplay.Text.Contains("."))
            {
                CalculatorDisplay.Text += ".";
            }
            _hasDecimal = true;
        }
    }

    private void CalculatorOperator_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            string op = button.Content?.ToString() ?? "+";
            
            if (!string.IsNullOrEmpty(_currentOperator) && !_newNumber)
            {
                Calculate();
            }
            
            _storedValue = _currentValue;
            _currentOperator = op switch
            {
                "÷" => "/",
                "×" => "*",
                "−" => "-",
                _ => op
            };
            _newNumber = true;
            _hasDecimal = false;
        }
    }

    private void CalculatorEquals_Click(object? sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(_currentOperator))
        {
            Calculate();
            _currentOperator = "";
            _newNumber = true;
        }
    }

    private void CalculatorClear_Click(object? sender, RoutedEventArgs e)
    {
        CalculatorDisplay.Text = "0";
        _currentValue = 0;
        _storedValue = 0;
        _currentOperator = "";
        _newNumber = true;
        _hasDecimal = false;
    }

    private void CalculatorSign_Click(object? sender, RoutedEventArgs e)
    {
        _currentValue = -_currentValue;
        CalculatorDisplay.Text = _currentValue.ToString();
    }

    private void CalculatorPercent_Click(object? sender, RoutedEventArgs e)
    {
        _currentValue = _storedValue * (_currentValue / 100);
        CalculatorDisplay.Text = _currentValue.ToString();
    }

    private void Calculate()
    {
        try
        {
            switch (_currentOperator)
            {
                case "+":
                    _currentValue = _storedValue + _currentValue;
                    break;
                case "-":
                    _currentValue = _storedValue - _currentValue;
                    break;
                case "*":
                    _currentValue = _storedValue * _currentValue;
                    break;
                case "/":
                    if (_currentValue != 0)
                        _currentValue = _storedValue / _currentValue;
                    else
                        CalculatorDisplay.Text = "Error";
                    break;
            }
            
            CalculatorDisplay.Text = _currentValue.ToString();
        }
        catch
        {
            CalculatorDisplay.Text = "Error";
        }
    }
}