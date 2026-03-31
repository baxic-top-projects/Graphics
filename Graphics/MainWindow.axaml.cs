using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Timers;
using Avalonia.VisualTree;
using Avalonia.Data;

namespace Graphics;

public partial class MainWindow : Window
{
    private int _counter = 0;
    private decimal _currentValue = 0;
    private decimal _storedValue = 0;
    private string _currentOperator = "";
    private bool _newNumber = true;
    private bool _hasDecimal = false;
    private int _notificationCount = 0;
    private bool isSnowing = false;
    private List<Snowflake> snowflakes = new List<Snowflake>();
    private System.Timers.Timer snowTimer;
    private Random random = new Random();
    private AnimalData animalData;

    public MainWindow()
    {
        InitializeComponent();
        this.Loaded += MainWindow_Loaded;
        snowTimer = new System.Timers.Timer();
        snowTimer.Interval = 50;
        snowTimer.Elapsed += SnowTimer_Elapsed;
        DataContext = new MainViewModel();
        DataContext = new FruitData();
        DataContext = new AnimalData();
        DataContext = new InstrumentData();
        DataContext = new BeverageData();

    }

    private void MainWindow_Loaded(object? sender, RoutedEventArgs e)
    {
        UpdateVersionInfo();
        var timer = new System.Timers.Timer(10000);
        timer.Elapsed += (s, e) =>
        {
            Dispatcher.UIThread.Post(() => { UpdateDynamicStatus(); });
        };
        timer.Start();
    }

    // ==================== МЕТОДЫ ДЛЯ ЖИВОТНЫХ ====================
    
    private void UpdateAnimalsCount()
    {
        if (AnimalsCountText != null && animalData != null)
        {
            AnimalsCountText.Text = $"Всего животных: {animalData.GetAnimalsCount()}";
        }
    }

    private void RandomAnimalButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            string oldAnimal = animalData.CurrentAnimal;
            animalData.SetRandomAnimal();
            animalData.ClickCount++;
            
            if (AnimalDisplayText != null)
            {
                AnimalDisplayText.Text = animalData.CurrentAnimal;
            }
            
            ShowNotification(
                _notificationCount + 1,
                $"🐾 Животное изменено!\nБыло: {oldAnimal}\nСтало: {animalData.CurrentAnimal}\nКликов: {animalData.ClickCount}",
                false
            );
            _notificationCount++;
            
            UpdateAnimalsCount();
            
            // Анимация кнопки
            if (sender is Button button)
            {
                var originalBackground = button.Background;
                button.Background = new SolidColorBrush(Color.Parse("#e67e22"));
                DispatcherTimer.RunOnce(() =>
                {
                    button.Background = originalBackground;
                }, TimeSpan.FromMilliseconds(300));
            }
        }
        catch (Exception ex)
        {
            ShowNotification(_notificationCount + 1, $"Ошибка: {ex.Message}", true);
            _notificationCount++;
        }
    }
    private async void CatchGameButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var nameInputWindow = new NameInputWindow();
        await nameInputWindow.ShowDialog(this);
    
        if (nameInputWindow.IsConfirmed)
        {
            var game = new CatchGameWindow(nameInputWindow.PlayerName);
            await game.ShowDialog(this);
        }
    }

    private void RemoveRandomAnimalButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            bool removed = animalData.RemoveRandomAnimal();
            
            if (removed)
            {
                if (AnimalDisplayText != null)
                {
                    AnimalDisplayText.Text = animalData.CurrentAnimal;
                }
                
                ShowNotification(
                    _notificationCount + 1,
                    $"🗑️ Удалено случайное животное!\nОсталось: {animalData.GetAnimalsCount()}\nТекущее: {animalData.CurrentAnimal}",
                    false
                );
                UpdateAnimalsCount();
            }
            else
            {
                ShowNotification(
                    _notificationCount + 1,
                    "⚠️ Нельзя удалить последнее животное!",
                    true
                );
            }
            _notificationCount++;
            
            // Анимация кнопки
            if (sender is Button button)
            {
                var originalBackground = button.Background;
                button.Background = new SolidColorBrush(Color.Parse("#c0392b"));
                DispatcherTimer.RunOnce(() =>
                {
                    button.Background = originalBackground;
                }, TimeSpan.FromMilliseconds(300));
            }
        }
        catch (Exception ex)
        {
            ShowNotification(_notificationCount + 1, $"Ошибка: {ex.Message}", true);
            _notificationCount++;
        }
    }

    private void NextAnimalButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            string oldAnimal = animalData.CurrentAnimal;
            animalData.NextAnimal();
            
            if (AnimalDisplayText != null)
            {
                AnimalDisplayText.Text = animalData.CurrentAnimal;
            }
            
            ShowNotification(
                _notificationCount + 1,
                $"➡️ Следующее животное\nБыло: {oldAnimal}\nСтало: {animalData.CurrentAnimal}",
                false
            );
            _notificationCount++;
        }
        catch (Exception ex)
        {
            ShowNotification(_notificationCount + 1, $"Ошибка: {ex.Message}", true);
            _notificationCount++;
        }
    }

    private void PrevAnimalButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            string oldAnimal = animalData.CurrentAnimal;
            animalData.PreviousAnimal();
            
            if (AnimalDisplayText != null)
            {
                AnimalDisplayText.Text = animalData.CurrentAnimal;
            }
            
            ShowNotification(
                _notificationCount + 1,
                $"⬅️ Предыдущее животное\nБыло: {oldAnimal}\nСтало: {animalData.CurrentAnimal}",
                false
            );
            _notificationCount++;
        }
        catch (Exception ex)
        {
            ShowNotification(_notificationCount + 1, $"Ошибка: {ex.Message}", true);
            _notificationCount++;
        }
    }

    // ==================== СНЕЖИНКИ ====================
    
    private class Snowflake
    {
        public TextBlock TextBlock { get; set; } = null!;
        public double X { get; set; }
        public double Y { get; set; }
        public double Speed { get; set; }
        public double Drift { get; set; }
    }
    
    private void ToggleSnow_Click(object? sender, RoutedEventArgs e)
    {
        isSnowing = !isSnowing;
        var button = sender as Button;
        if (isSnowing)
        {
            button!.Content = "❄️ Снег (вкл)";
            button!.Background = new SolidColorBrush(Color.Parse("#E67E22"));
            StartSnow();
        }
        else
        {
            button!.Content = "❄️ Снег";
            button!.Background = new SolidColorBrush(Color.Parse("#4A90E2"));
            StopSnow();
        }
    }
    
    private void StartSnow()
    {
        for (int i = 0; i < 100; i++)
        {
            CreateSnowflake();
        }
        snowTimer.Start();
    }
    
    private void StopSnow()
    {
        snowTimer.Stop();
        Dispatcher.UIThread.Post(() =>
        {
            foreach (var snowflake in snowflakes)
            {
                if (SnowCanvas?.Children.Contains(snowflake.TextBlock) == true)
                    SnowCanvas.Children.Remove(snowflake.TextBlock);
            }
            snowflakes.Clear();
        });
    }
    
    private void CreateSnowflake()
    {
        Dispatcher.UIThread.Post(() =>
        {
            var snowflakeText = new TextBlock
            {
                Text = GetRandomSnowflakeSymbol(),
                Foreground = new SolidColorBrush(Color.FromRgb(255, 255, 255)),
                FontSize = random.Next(16, 32),
                Opacity = random.NextDouble() * 0.5 + 0.5
            };

            double canvasWidth = SnowCanvas?.Bounds.Width > 0 ? SnowCanvas.Bounds.Width : 800;
            double x = random.NextDouble() * canvasWidth;
            double y = random.NextDouble() * -200 - 50;

            Canvas.SetLeft(snowflakeText, x);
            Canvas.SetTop(snowflakeText, y);
            SnowCanvas?.Children.Add(snowflakeText);

            var snowflake = new Snowflake
            {
                TextBlock = snowflakeText,
                X = x,
                Y = y,
                Speed = random.NextDouble() * 1 + 0.3,
                Drift = random.NextDouble() * 0.5 - 0.25
            };

            snowflakes.Add(snowflake);
        });
    }
    
    private string GetRandomSnowflakeSymbol()
    {
        string[] symbols = { "❄️", "❅", "❆", "✻", "✼", "❉" };
        return symbols[random.Next(symbols.Length)];
    }
    
    private void SnowTimer_Elapsed(object? sender, ElapsedEventArgs e)
    {
        if (!isSnowing) return;

        Dispatcher.UIThread.Post(() =>
        {
            double canvasWidth = SnowCanvas?.Bounds.Width ?? 0;
            double canvasHeight = SnowCanvas?.Bounds.Height ?? 0;

            if (canvasWidth <= 0 || canvasHeight <= 0) return;

            if (snowflakes.Count < 150 && random.NextDouble() < 0.15)
            {
                CreateSnowflake();
            }

            for (int i = snowflakes.Count - 1; i >= 0; i--)
            {
                var snowflake = snowflakes[i];
                snowflake.Y += snowflake.Speed;
                snowflake.X += Math.Sin(snowflake.Y / 50) * 0.3 + snowflake.Drift;

                if (snowflake.Y > canvasHeight + 50 ||
                    snowflake.X < -50 ||
                    snowflake.X > canvasWidth + 50)
                {
                    if (SnowCanvas?.Children.Contains(snowflake.TextBlock) == true)
                        SnowCanvas.Children.Remove(snowflake.TextBlock);
                    snowflakes.RemoveAt(i);

                    if (isSnowing)
                    {
                        CreateSnowflake();
                    }
                }
                else
                {
                    Canvas.SetLeft(snowflake.TextBlock, snowflake.X);
                    Canvas.SetTop(snowflake.TextBlock, snowflake.Y);

                    if (random.NextDouble() < 0.01)
                    {
                        snowflake.TextBlock.Opacity = random.NextDouble() * 0.3 + 0.6;
                    }
                }
            }
        });
    }

    // ==================== УВЕДОМЛЕНИЯ ====================
    
    private void ShowNotification(int number, string message, bool isError = false)
    {
        var baseTitle = (string?)this.Resources["NotificationTitle"] ?? "Уведомление";
        
        var notification = new Border
        {
            Width = 300,
            Margin = new Thickness(0, 0, 0, 10),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(15),
            Background = new SolidColorBrush(isError ? Color.Parse("#e74c3c") : Color.Parse("#00b894")),
            BoxShadow = new BoxShadows(new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 4,
                Blur = 15,
                Color = Color.Parse("#40000000")
            })
        };
        
        var stackPanel = new StackPanel { Spacing = 5 };
        var titleText = new TextBlock
        {
            Text = $"{baseTitle} #{number}",
            FontSize = 16,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.White
        };
        var messageText = new TextBlock
        {
            Text = message,
            FontSize = 14,
            Foreground = Brushes.White,
            TextWrapping = TextWrapping.Wrap
        };
        stackPanel.Children.Add(titleText);
        stackPanel.Children.Add(messageText);
        notification.Child = stackPanel;
        
        var container = NotificationContainer;
        if (container != null)
        {
            container.Children.Add(notification);
        
            notification.Opacity = 0;
            var fadeInTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(20)
            };
            int fadeSteps = 0;
            fadeInTimer.Tick += (s, e) =>
            {
                fadeSteps++;
                notification.Opacity = fadeSteps / 10.0;
                if (fadeSteps >= 10)
                    fadeInTimer.Stop();
            };
            fadeInTimer.Start();
            
            DispatcherTimer.RunOnce(() =>
            {
                var fadeOutTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(20)
                };
                int fadeOutSteps = 10;
                fadeOutTimer.Tick += (s, e) =>
                {
                    fadeOutSteps--;
                    notification.Opacity = fadeOutSteps / 10.0;
                    if (fadeOutSteps <= 0)
                    {
                        fadeOutTimer.Stop();
                        container.Children.Remove(notification);
                    }
                };
                fadeOutTimer.Start();
            }, TimeSpan.FromSeconds(3));
        }
    }

    // ==================== ОСТАЛЬНЫЕ МЕТОДЫ ====================
    
    private void UpdateVersionInfo()
    {
        var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
        var versionString = version != null
            ? $"Graphics v{version.Major}.{version.Minor}.{version.Build}"
            : "Graphics v1.0.0";
        if (this.Resources.ContainsKey("AppVersion"))
            this.Resources["AppVersion"] = versionString;
        var buildDate = System.IO.File.GetLastWriteTime(AppContext.BaseDirectory);
        if (this.Resources.ContainsKey("AppBuildDate"))
            this.Resources["AppBuildDate"] = buildDate.Year.ToString();
    }

    private void UpdateDynamicStatus()
    {
        var random = new Random();
        var statusMessages = new[]
        {
            "Все системы работают",
            "Обработано запросов: " + _counter,
            "Активность: нормальная",
            "Загрузка: " + random.Next(10, 50) + "%"
        };
        if (this.Resources.ContainsKey("DeveloperName"))
            this.Resources["DeveloperName"] = "Статус: " + statusMessages[random.Next(statusMessages.Length)];
    }

    private void CounterButton_Click(object? sender, RoutedEventArgs e)
    {
        _counter++;
        CounterButton.Content = $"Счетчик: {_counter}";
        UpdateDynamicStatus();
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
        InputTextBox.Text = "Права и обязанности пользователя\nИспользуйте программу только в законных целях. Запрещено модифицировать, копировать или распространять без разрешения.\n\nОграничение ответственности\nМы не несем ответственности за убытки при использовании программы.\n\nОбновления и изменения\nМожем вносить изменения без предварительного уведомления.\n\nЗавершение использования\nПри нарушении условий доступ прекращается.";
    }

    private void NotificationButton_Click(object? sender, RoutedEventArgs e)
    {
        _notificationCount++;
        ShowNotification(
            _notificationCount,
            $"Это динамическое уведомление создано в {DateTime.Now:HH:mm:ss}",
            isError: _notificationCount % 5 == 0
        );
    }

    private void Fireworks_Click(object? sender, RoutedEventArgs e)
    {
        FireworksText.IsVisible = !FireworksText.IsVisible;
    }

    private void Window_PointerMoved(object? sender, PointerEventArgs e)
    {
        if (CursorBall != null)
        {
            var grid = this.FindControl<Avalonia.Controls.Grid>("GameGrid");
            if (grid != null)
            {
                var point = e.GetPosition(grid);
                var x = point.X - 10;
                var y = point.Y - 10;
                CursorBall.Margin = new Thickness(x, y, 0, 0);
            }
        }
    }

    private void AboutButton_Click(object? sender, RoutedEventArgs e)
    {
        var version = (string?)this.Resources["AppVersion"];
        var buildDate = (string?)this.Resources["AppBuildDate"];
        var developer = (string?)this.Resources["DeveloperName"];
        InputTextBox.Text = $"Graphics — приложение на Avalonia UI\nВерсия: {version}\nДата сборки: {buildDate}\nРазработчик: {developer}\nПлатформа: .NET";
    }

    private void ShowRandomTime_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            string currentTime = DateTime.Now.ToString("HH:mm:ss");
            string currentDate = DateTime.Now.ToString("dd.MM.yyyy");
            string timeMessage = $"🕐 {currentTime}\n📅 {currentDate}";
            RandomTimeText.Text = timeMessage;
            
            var grid = this.FindControl<Avalonia.Controls.Grid>("GameGrid");
            if (grid != null)
            {
                grid.UpdateLayout();
                double maxX = Math.Max(0, grid.Bounds.Width - 250);
                double maxY = Math.Max(0, grid.Bounds.Height - 80);
                double randomX = random.NextDouble() * maxX;
                double randomY = random.NextDouble() * maxY;
                RandomTimeText.Margin = new Thickness(randomX, randomY, 0, 0);
                RandomTimeText.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
                RandomTimeText.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
            }
            
            RandomTimeText.IsVisible = true;
            RandomTimeText.Opacity = 0;
            var fadeInTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
            int fadeSteps = 0;
            fadeInTimer.Tick += (s, args) =>
            {
                fadeSteps++;
                RandomTimeText.Opacity = fadeSteps / 10.0;
                if (fadeSteps >= 10)
                    fadeInTimer.Stop();
            };
            fadeInTimer.Start();
            
            DispatcherTimer.RunOnce(() =>
            {
                var fadeOutTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
                int fadeOutSteps = 10;
                fadeOutTimer.Tick += (s, args) =>
                {
                    fadeOutSteps--;
                    RandomTimeText.Opacity = fadeOutSteps / 10.0;
                    if (fadeOutSteps <= 0)
                    {
                        fadeOutTimer.Stop();
                        RandomTimeText.IsVisible = false;
                    }
                };
                fadeOutTimer.Start();
            }, TimeSpan.FromSeconds(3));
        }
        catch (Exception ex)
        {
            InputTextBox.Text = $"Ошибка: {ex.Message}";
        }
    }

    private void OpenDocs_Click(object sender, RoutedEventArgs e)
    {
        var url = (string?)Resources["DocsUrl"] ?? "https://docs.example.com";
        try
        {
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при открытии ссылки: {ex.Message}");
        }
    }
    
    private void Button_Click(object? sender, RoutedEventArgs e)
    {
        Resources["BtnText"] = "Нажато!";
        Resources["BtnColor"] = new SolidColorBrush(Colors.Red);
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
                case "+": _currentValue = _storedValue + _currentValue; break;
                case "-": _currentValue = _storedValue - _currentValue; break;
                case "*": _currentValue = _storedValue * _currentValue; break;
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
    private void DeleteRandomButton_Click(object? sender, RoutedEventArgs e)
{
    try
    {
        // Получаем все кнопки в окне, используя визуальное дерево
        var allButtons = this.GetVisualDescendants().OfType<Button>().ToList();

        // Исключаем саму кнопку, которую мы нажали
        var currentButton = sender as Button;
        var buttonsToDelete = allButtons.Where(b => b != currentButton).ToList();

        if (buttonsToDelete.Count == 0)
        {
            // Если удалять нечего, показываем уведомление
            ShowNotification(_notificationCount + 1, "Нет доступных кнопок для удаления", false);
            _notificationCount++;
            return;
        }

        // Выбираем случайную кнопку
        var randomButton = buttonsToDelete[random.Next(buttonsToDelete.Count)];
        string buttonContent = randomButton.Content?.ToString() ?? "неизвестная кнопка";

        // Пытаемся удалить кнопку из родительского контейнера
        bool removed = false;
        if (randomButton.Parent is Panel parentPanel)
        {
            parentPanel.Children.Remove(randomButton);
            removed = true;
        }
        else
        {
            // Если родитель не Panel, просто скрываем кнопку
            randomButton.IsVisible = false;
            removed = false;
        }

        // Уведомление об удалении
        string message = removed 
            ? $"🗑️ Кнопка \"{buttonContent}\" удалена!"
            : $"👻 Кнопка \"{buttonContent}\" скрыта (удаление невозможно).";
        
        ShowNotification(_notificationCount + 1, message, false);
        _notificationCount++;
        
        // Анимация для нажатой кнопки
        if (sender is Button button)
        {
            var originalBackground = button.Background;
            button.Background = new SolidColorBrush(Color.Parse("#c0392b"));
            DispatcherTimer.RunOnce(() =>
            {
                button.Background = originalBackground;
            }, TimeSpan.FromMilliseconds(300));
        }
    }
    catch (Exception ex)
    {
        ShowNotification(_notificationCount + 1, $"Ошибка: {ex.Message}", true);
        _notificationCount++;
    }
}
    // Диалоговое окно
private async void ShowDialog_Click(object? sender, RoutedEventArgs e)
{
    try
    {
        // Создаем диалоговое окно с сообщением
        var dialog = new DialogWindow(
            "Вы уверены, что хотите продолжить?\n\nЭто действие может повлиять на работу приложения.", 
            "Подтверждение действия"
        );
        
        // Показываем диалог и ждем результат
        var result = await dialog.ShowDialogAsync(this);
        
        // Обрабатываем результат
        if (result == "OK")
        {
            // Пользователь нажал OK
            ShowNotification(
                _notificationCount + 1,
                "✅ Действие подтверждено!\nВы выбрали продолжить.",
                false
            );
            _notificationCount++;
            
            // Здесь можно добавить логику для подтвержденного действия
            // Например, увеличить счетчик
            _counter++;
            if (CounterButton != null)
            {
                CounterButton.Content = $"Счетчик: {_counter}";
            }
            
            // Или изменить цвет фона на короткое время
            if (GameGrid != null)
            {
                var originalBackground = GameGrid.Background;
                GameGrid.Background = new SolidColorBrush(Color.Parse("#00b89440"));
                DispatcherTimer.RunOnce(() =>
                {
                    GameGrid.Background = originalBackground;
                }, TimeSpan.FromMilliseconds(500));
            }
        }
        else if (result == "Cancel")
        {
            // Пользователь нажал Отмена
            ShowNotification(
                _notificationCount + 1,
                "❌ Действие отменено.\nВы выбрали не продолжать.",
                true
            );
            _notificationCount++;
            
            // Анимация для кнопки отмены
            if (sender is Button button)
            {
                var originalBackground = button.Background;
                button.Background = new SolidColorBrush(Color.Parse("#e74c3c"));
                DispatcherTimer.RunOnce(() =>
                {
                    button.Background = originalBackground;
                }, TimeSpan.FromMilliseconds(300));
            }
        }
        else
        {
            // Если результат не определен (например, закрыли окно)
            ShowNotification(
                _notificationCount + 1,
                "⚠️ Диалоговое окно было закрыто без выбора.",
                true
            );
            _notificationCount++;
        }
    }
    catch (Exception ex)
    {
        // Обработка ошибок
        ShowNotification(
            _notificationCount + 1,
            $"❌ Ошибка при открытии диалога:\n{ex.Message}",
            true
        );
        _notificationCount++;
    }
}
}