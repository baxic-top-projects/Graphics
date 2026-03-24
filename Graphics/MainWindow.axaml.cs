using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

using Avalonia.Metadata;
using System;
using System.Diagnostics;

using System.Diagnostics;


namespace Graphics;

public partial class MainWindow : Window
{



    private int _counter = 0;
    private decimal _currentValue = 0;
    private decimal _storedValue = 0;
    private string _currentOperator = "";
    private bool _newNumber = true;
    private bool _hasDecimal = false;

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
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://rutube.ru/",
            UseShellExecute = true
        });
    }

    private void ToggleBoom_Click(object? sender, RoutedEventArgs e)
    {
        BoomText.IsVisible = !BoomText.IsVisible;
    }

    private void Doks_Click(object? sender, RoutedEventArgs e)
    {
        DoksTekst.IsVisible = !DoksTekst.IsVisible;
    }



    private void ToggleMessage_Click(object? sender, RoutedEventArgs e)
    {
        MessageText.IsVisible = !MessageText.IsVisible;
    }


    public void Click1(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text =
            "Права и обязанности пользователяИспользуйте программу только в законных целях. Запрещено модифицировать, копировать или распространять без разрешения. Не использовать для незаконных действий.\nОграничение ответственностиМы не несем ответственности за убытки при использовании программы.\nОбновления и измененияМожем вносить изменения без предварительного уведомления.\nЗавершение использованияПри нарушении условий доступ прекращается.";
    }

    public void Click2(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Спасибо за ознакомление с соглашением!";
    }

    private void Fireworks_Click(object? sender, RoutedEventArgs e)
    {
        FireworksText.IsVisible = !FireworksText.IsVisible;
    }

    private void Window_PointerMoved(object? sender, PointerEventArgs e)
    {
        if (CursorBall != null)
        {
            // Получаем координаты относительно Grid (центральной области)
            var grid = this.FindControl<Avalonia.Controls.Grid>("GameGrid");
            if (grid != null)
            {
                var point = e.GetPosition(grid);
                // Центрируем шарик (размер 20x20, значит -10 для центра)
                var x = point.X - 10;
                var y = point.Y - 10;
                CursorBall.Margin = new Thickness(x, y, 0, 0);
            }
        }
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

    private void SnakeButton_Click(object? sender, RoutedEventArgs e)
    {
        var snakeWindow = new SnakeWindow();
        snakeWindow.Show();
    }

    private void OpenDocs_Click(object sender, RoutedEventArgs e)
    {
        var url = (string)Resources["DocsUrl"];
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            // Можно добавить обработку ошибок или вывод сообщения
            Console.WriteLine($"Ошибка при открытии ссылки: {ex.Message}");
        }

    }
}    


