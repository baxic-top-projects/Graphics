using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Graphics
{
    public partial class MainWindow : Window
    {
        private int _counter = 0;
        private string _currentOperator = "";
        private double _firstNumber = 0;
        private bool _isNewEntry = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Обработчик движения мыши для шарика
        private void Window_PointerMoved(object sender, PointerEventArgs e)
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