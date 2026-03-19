using Avalonia.Controls;
using Avalonia.Interactivity;
<<<<<<< HEAD
<<<<<<< HEAD
using System;
=======
>>>>>>> af0a919a6783ec7b14e4c9de924eacdddc0917e9
using System.Diagnostics;

namespace Graphics;

public partial class MainWindow : Window
{
<<<<<<< HEAD
<<<<<<< HEAD
    public partial class MainWindow : Window
    {
        private int _counter = 0;
        private string _currentOperator = "";
        private double _firstNumber = 0;
        private bool _isNewEntry = true;
=======
=======
>>>>>>> af0a919a6783ec7b14e4c9de924eacdddc0917e9
    private int _counter = 0;
    private decimal _currentValue = 0;
    private decimal _storedValue = 0;
    private string _currentOperator = "";
    private bool _newNumber = true;
    private bool _hasDecimal = false;
<<<<<<< HEAD
    
    // Добавленные поля для салюта
    private bool _isFireworksVisible = false;
    private bool _isCountingDown = false;
>>>>>>> 192c32f78f06352658e070f78b0f0f5b2bb1f1ab
=======

    public MainWindow()
    {
        InitializeComponent();
    }
>>>>>>> af0a919a6783ec7b14e4c9de924eacdddc0917e9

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
        for (int i = 0; i < 3; i++)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://max.ru/",
                UseShellExecute = true
            });
        }
<<<<<<< HEAD

<<<<<<< HEAD
        // Обработчик движения мыши для шарика
        private void Window_PointerMoved(object sender, PointerEventArgs e)
=======
=======
    }

>>>>>>> af0a919a6783ec7b14e4c9de924eacdddc0917e9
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

    private void Fireworks_Click(object? sender, RoutedEventArgs e)
    {
<<<<<<< HEAD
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
>>>>>>> 192c32f78f06352658e070f78b0f0f5b2bb1f1ab
        {
            if (CursorBall != null)
            {
                var point = e.GetPosition(this);
                // Смещаем шарик так, чтобы его центр был на позиции курсора
                CursorBall.Margin = new Thickness(
                    point.X - CursorBall.Width / 2,
                    point.Y - CursorBall.Height / 2,
                    0, 0);
            }
        }

        // Обработчики для счетчика
        private void AddTenButton_Click(object sender, RoutedEventArgs e)
        {
            _counter += 10;
            UpdateCounterButton();
        }

        private void CounterButton_Click(object sender, RoutedEventArgs e)
        {
            _counter++;
            UpdateCounterButton();
        }

        private void UpdateCounterButton()
        {
            CounterButton.Content = $"Счетчик: {_counter}";
        }

        // Обработчики для кнопок действий
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = "";
        }

        private void Action1_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = "СКАЧАЙ MAX нажата!";
        }

        private void Action2_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = "Действие 2 выполнено!";
        }

        private void Action3_Click(object sender, RoutedEventArgs e)
        {
            // Открываем YouTube в браузере по умолчанию
            string url = "https://www.youtube.com";
            
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    Process.Start("xdg-open", url);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    Process.Start("open", url);
                }
                
                InputTextBox.Text = "Открываем YouTube...";
            }
            catch (Exception ex)
            {
                InputTextBox.Text = $"Ошибка открытия YouTube: {ex.Message}";
            }
        }

        private void ToggleBoom_Click(object sender, RoutedEventArgs e)
        {
            BoomText.IsVisible = !BoomText.IsVisible;
        }

        private void ToggleMessage_Click(object sender, RoutedEventArgs e)
        {
            MessageText.IsVisible = !MessageText.IsVisible;
        }

        private void Fireworks_Click(object sender, RoutedEventArgs e)
        {
            FireworksText.IsVisible = !FireworksText.IsVisible;
        }

        // Обработчики для калькулятора
        private void CalculatorNumber_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            if (_isNewEntry || CalculatorDisplay.Text == "0")
            {
                CalculatorDisplay.Text = button.Content.ToString();
                _isNewEntry = false;
            }
            else
            {
                CalculatorDisplay.Text += button.Content.ToString();
            }
        }

        private void CalculatorDecimal_Click(object sender, RoutedEventArgs e)
        {
            if (_isNewEntry)
            {
                CalculatorDisplay.Text = "0.";
                _isNewEntry = false;
            }
            else if (!CalculatorDisplay.Text.Contains("."))
            {
                CalculatorDisplay.Text += ".";
            }
        }

        private void CalculatorOperator_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            _firstNumber = double.Parse(CalculatorDisplay.Text);
            _currentOperator = button.Content.ToString();
            _isNewEntry = true;
        }

        private void CalculatorEquals_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentOperator)) return;

            double secondNumber = double.Parse(CalculatorDisplay.Text);
            double result = 0;

            switch (_currentOperator)
            {
                case "+":
                    result = _firstNumber + secondNumber;
                    break;
                case "−":
                    result = _firstNumber - secondNumber;
                    break;
                case "×":
                    result = _firstNumber * secondNumber;
                    break;
                case "÷":
                    if (secondNumber != 0)
                        result = _firstNumber / secondNumber;
                    else
                    {
                        CalculatorDisplay.Text = "Error";
                        _isNewEntry = true;
                        _currentOperator = "";
                        return;
                    }
                    break;
            }

            CalculatorDisplay.Text = result.ToString();
            _isNewEntry = true;
            _currentOperator = "";
        }

        private void CalculatorClear_Click(object sender, RoutedEventArgs e)
        {
            CalculatorDisplay.Text = "0";
            _firstNumber = 0;
            _currentOperator = "";
            _isNewEntry = true;
        }

        private void CalculatorSign_Click(object sender, RoutedEventArgs e)
        {
            if (CalculatorDisplay.Text != "0")
            {
                double value = double.Parse(CalculatorDisplay.Text);
                value = -value;
                CalculatorDisplay.Text = value.ToString();
            }
        }

        private void CalculatorPercent_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(CalculatorDisplay.Text);
            value = value / 100;
            CalculatorDisplay.Text = value.ToString();
        }
    }
}
=======
        FireworksText.IsVisible = !FireworksText.IsVisible;
    }

    private void AboutButton_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Graphics — приложение на Avalonia UI\nВерсия: 1.0\nПлатформа: .NET";
    }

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
            else if (!(CalculatorDisplay.Text?.Contains(".") ?? false))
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
>>>>>>> af0a919a6783ec7b14e4c9de924eacdddc0917e9
