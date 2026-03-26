using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using System.Diagnostics;
using System.Timers;
using System.Linq;
using Avalonia.VisualTree;


namespace Graphics;

public partial class MainWindow : Window
{
    private int _counter = 0;
    private decimal _currentValue = 0;
    private decimal _storedValue = 0;
    private string _currentOperator = "";
    private bool _newNumber = true;
    private bool _hasDecimal;
    private int _notificationCount = 0;

    // Для динамической смены темы
    private bool _isDarkTheme = true;
    
    // ПОЛЯ ДЛЯ СНЕЖИНОК (ДОБАВЛЕНЫ)
    private List<Snowflake> snowflakes = new List<Snowflake>();
    private System.Timers.Timer snowTimer;
    private bool isSnowing = false;
    private Random random = new Random();

    public MainWindow()
    {
        InitializeComponent();

        // Подписываемся на событие загрузки окна
        this.Loaded += MainWindow_Loaded;
        
        // Инициализация таймера для снежинок (ДОБАВЛЕНО)
        snowTimer = new System.Timers.Timer();
        snowTimer.Interval = 50; // Более плавная анимация
        snowTimer.Elapsed += SnowTimer_Elapsed;
        DataContext = new MainViewModel();
    }

    private void MainWindow_Loaded(object? sender, RoutedEventArgs e)
    {
        // Динамически обновляем информацию о версии
        UpdateVersionInfo();

        // Запускаем таймер для демонстрации динамического обновления ресурсов
        var timer = new System.Timers.Timer(10000); // Обновляем каждые 10 секунд
        timer.Elapsed += (s, e) =>
        {
            // Используем Dispatcher для обновления UI из другого потока
            Avalonia.Threading.Dispatcher.UIThread.Post(() => { UpdateDynamicStatus(); });
        };
        timer.Start();
    }

    private void UpdateVersionInfo()
    {
        // Динамически обновляем версию приложения
        var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
        var versionString = version != null
            ? $"Graphics v{version.Major}.{version.Minor}.{version.Build}"
            : "Graphics v1.0.0";

        if (this.Resources.ContainsKey("AppVersion"))
            this.Resources["AppVersion"] = versionString;

        // Обновляем дату сборки
        var buildDate = System.IO.File.GetLastWriteTime(AppContext.BaseDirectory);
        if (this.Resources.ContainsKey("AppBuildDate"))
            this.Resources["AppBuildDate"] = buildDate.Year.ToString();
    }

    private void UpdateDynamicStatus()
    {
        // Динамическое обновление статуса (демонстрация)
        var random = new Random();
        var statusMessages = new[]
        {
            "Все системы работают",
            "Обработано запросов: " + _counter,
            "Активность: нормальная",
            "Загрузка: " + random.Next(10, 50) + "%"
        };

        // Обновляем динамический текст в информационной панели
        if (this.Resources.ContainsKey("DeveloperName"))
            this.Resources["DeveloperName"] = "Статус: " + statusMessages[random.Next(statusMessages.Length)];
    }

    private void ChangeTheme_Click(object? sender, RoutedEventArgs e)
    {
        _isDarkTheme = !_isDarkTheme;

        if (_isDarkTheme)
        {
            // Темная тема
            this.Resources["MainBackground"] = new SolidColorBrush(Color.Parse("#1a1a2e"));
            this.Resources["PanelBackground"] = new SolidColorBrush(Color.Parse("#2d2d44"));
            this.Resources["PrimaryForeground"] = new SolidColorBrush(Color.Parse("#eaeaea"));
            this.Resources["SecondaryForeground"] = new SolidColorBrush(Color.Parse("#b0b0b0"));
            this.Resources["ButtonBackground"] = new SolidColorBrush(Color.Parse("#3d3d5c"));
            this.Resources["ButtonHoverBackground"] = new SolidColorBrush(Color.Parse("#4a4a6a"));
            this.Resources["BallColor"] = new SolidColorBrush(Color.Parse("#808080"));
        }
        else
        {
            // Светлая тема
            this.Resources["MainBackground"] = new SolidColorBrush(Color.Parse("#f5f5f5"));
            this.Resources["PanelBackground"] = new SolidColorBrush(Color.Parse("#ffffff"));
            this.Resources["PrimaryForeground"] = new SolidColorBrush(Color.Parse("#2c3e50"));
            this.Resources["SecondaryForeground"] = new SolidColorBrush(Color.Parse("#7f8c8d"));
            this.Resources["ButtonBackground"] = new SolidColorBrush(Color.Parse("#ecf0f1"));
            this.Resources["ButtonHoverBackground"] = new SolidColorBrush(Color.Parse("#bdc3c7"));
            this.Resources["BallColor"] = new SolidColorBrush(Color.Parse("#3498db"));
        }

        // Обновляем текст кнопки
        if (sender is Button btn)
            btn.Content = _isDarkTheme ? "🌙 Темная тема" : "☀️ Светлая тема";
    }

    private void UpdateUrls_Click(object? sender, RoutedEventArgs e)
    {
        // Динамическое обновление URL-адресов
        var random = new Random();
        var versions = new[] { "v1", "v2", "beta", "stable", "latest" };
        var randomVersion = versions[random.Next(versions.Length)];

        // Обновляем документацию
        this.Resources["CurrentDocsUrl"] = $"https://docs.example.com/{randomVersion}";

        // Обновляем URL поддержки
        var supportVersions = new[] { "support", "help", "assistance", "faq" };
        var randomSupport = supportVersions[random.Next(supportVersions.Length)];
        this.Resources["CurrentSupportUrl"] = $"https://{randomSupport}.example.com";

        // Обновляем URL обновлений
        var updateVersions = new[] { "updates", "download", "releases", "patch" };
        var randomUpdate = updateVersions[random.Next(updateVersions.Length)];
        this.Resources["CurrentUpdateUrl"] = $"https://updates.example.com/{randomUpdate}";

        // Показываем сообщение об обновлении
        var newDocsUrl = (string?)this.Resources["CurrentDocsUrl"];
        var newSupportUrl = (string?)this.Resources["CurrentSupportUrl"];

        InputTextBox.Text = $"URL-адреса обновлены!\nДокументация: {newDocsUrl}\nПоддержка: {newSupportUrl}";

        // Анимация кнопки (демонстрация динамического изменения стиля)
        if (sender is Button btn)
        {
            var originalBackground = btn.Background;
            btn.Background = new SolidColorBrush(Color.Parse("#27ae60"));

            // Возвращаем исходный цвет через 500мс
            var timer = new System.Timers.Timer(500);
            timer.Elapsed += (s, e) =>
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(() => { btn.Background = originalBackground; });
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }
    }

    /// <summary>
    /// Создаёт динамическое уведомление (Toast Notification)
    /// </summary>
    private void ShowNotification(int number, string message, bool isError = false)
    {
        // Получаем базовый текст из динамического ресурса
        var baseTitle = (string?)this.Resources["NotificationTitle"] ?? "Уведомление";

        // Динамическое создание Border - контейнера уведомления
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

        // Динамическое создание контента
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

        // Добавляем в контейнер
        var container = NotificationContainer;
        container.Children.Add(notification);

        // Анимация появления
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

        // Автоудаление через 3 секунды
        DispatcherTimer.RunOnce(() =>
        {
            // Анимация исчезновения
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

    // ==================== МЕТОДЫ ДЛЯ СНЕЖИНОК (ДОБАВЛЕНЫ) ====================
    
    // Класс для снежинки
    private class Snowflake
    {
        public TextBlock TextBlock { get; set; } = null!;
        public double X { get; set; }
        public double Y { get; set; }
        public double Speed { get; set; }
        public double Drift { get; set; }
    }
    private void DeleteRandomButton_Click(object? sender, RoutedEventArgs e)
    {
        // Найти все кнопки в окне
        var allButtons = this.GetVisualDescendants()
            .OfType<Button>()
            .ToList();

        // Исключить саму кнопку
        var currentButton = sender as Button;
        if (currentButton != null)
            allButtons.Remove(currentButton);

        if (allButtons.Count == 0)
        {
            ShowNotification(++_notificationCount, "Нет кнопок для удаления!", true);
            return;
        }

        // Выбрать случайную кнопку
        var random = new Random();
        var buttonToDelete = allButtons[random.Next(allButtons.Count)];
        var buttonContent = buttonToDelete.Content?.ToString() ?? "неизвестная кнопка";

        // Удалить кнопку
        if (buttonToDelete.Parent is Panel parentPanel)
        {
            parentPanel.Children.Remove(buttonToDelete);
            ShowNotification(++_notificationCount, $"🗑️ Удалена кнопка: {buttonContent}");
        }
        else
        {
            ShowNotification(++_notificationCount, "Не удалось удалить кнопку", true);
        }
    }
    
    // Метод для включения/выключения снега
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
        // Создаем 100 снежинок для красивого эффекта
        for (int i = 0; i < 100; i++)
        {
            CreateSnowflake();
        }
        snowTimer.Start();
    }
    
    private void StopSnow()
    {
        snowTimer.Stop();

        // Очищаем все снежинки в потоке UI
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
            double canvasHeight = SnowCanvas?.Bounds.Height > 0 ? SnowCanvas.Bounds.Height : 600;

            double x = random.NextDouble() * canvasWidth;
            // Начинаем сверху за пределами экрана
            double y = random.NextDouble() * -200 - 50;

            Canvas.SetLeft(snowflakeText, x);
            Canvas.SetTop(snowflakeText, y);
            SnowCanvas?.Children.Add(snowflakeText);

            var snowflake = new Snowflake
            {
                TextBlock = snowflakeText,
                X = x,
                Y = y,
                Speed = random.NextDouble() * 1 + 0.3, // Медленное падение
                Drift = random.NextDouble() * 0.5 - 0.25 // Плавное покачивание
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

            // Добавляем новые снежинки сверху для непрерывного снега
            if (snowflakes.Count < 150 && random.NextDouble() < 0.15)
            {
                CreateSnowflake();
            }

            // Обновляем позиции
            for (int i = snowflakes.Count - 1; i >= 0; i--)
            {
                var snowflake = snowflakes[i];

                snowflake.Y += snowflake.Speed;
                snowflake.X += Math.Sin(snowflake.Y / 50) * 0.3 + snowflake.Drift; // Волнообразное движение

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

                    // Мягкое мерцание
                    if (random.NextDouble() < 0.01)
                    {
                        snowflake.TextBlock.Opacity = random.NextDouble() * 0.3 + 0.6;
                    }
                }
            }
        });
    }

    // ==================== ОСТАЛЬНЫЕ СУЩЕСТВУЮЩИЕ МЕТОДЫ ====================
    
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
        InputTextBox.Text =
            "Права и обязанности пользователяИспользуйте программу только в законных целях. Запрещено модифицировать, копировать или распространять без разрешения. Не использовать для незаконных действий.\nОграничение ответственностиМы не несем ответственности за убытки при использовании программы.\nОбновления и измененияМожем вносить изменения без предварительного уведомления.\nЗавершение использованияПри нарушении условий доступ прекращается.";
    }

    public void Click2(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Спасибо за ознакомление с соглашением!";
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

        InputTextBox.Text =
            $"Graphics — приложение на Avalonia UI\nВерсия: {version}\nДата сборки: {buildDate}\nРазработчик: {developer}\nПлатформа: .NET";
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
    }private void ShowRandomTime_Click(object? sender, RoutedEventArgs e)
{
    try
    {
        // Получаем текущее время и дату
        string currentTime = DateTime.Now.ToString("HH:mm:ss");
        string currentDate = DateTime.Now.ToString("dd.MM.yyyy");
        string timeMessage = $"🕐 {currentTime}\n📅 {currentDate}";
        
        // Устанавливаем текст
        RandomTimeText.Text = timeMessage;
        
        // Получаем размеры GameGrid
        var grid = this.FindControl<Avalonia.Controls.Grid>("GameGrid");
        if (grid != null)
        {
            // Принудительно обновляем макет для получения корректных размеров
            grid.UpdateLayout();
            
            // Рассчитываем максимальные координаты с отступами
            double maxX = Math.Max(0, grid.Bounds.Width - 250);
            double maxY = Math.Max(0, grid.Bounds.Height - 80);
            
            // Генерируем случайные координаты
            var random = new Random();
            double randomX = random.NextDouble() * maxX;
            double randomY = random.NextDouble() * maxY;
            
            // Устанавливаем позицию
            RandomTimeText.Margin = new Thickness(randomX, randomY, 0, 0);
            RandomTimeText.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
            RandomTimeText.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        }
        
        // Показываем текст
        RandomTimeText.IsVisible = true;
        
        // Анимация появления
        RandomTimeText.Opacity = 0;
        var fadeInTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(20)
        };
        int fadeSteps = 0;
        fadeInTimer.Tick += (s, args) =>
        {
            fadeSteps++;
            RandomTimeText.Opacity = fadeSteps / 10.0;
            if (fadeSteps >= 10)
                fadeInTimer.Stop();
        };
        fadeInTimer.Start();
        
        // Автоматически скрываем через 3 секунды с анимацией исчезновения
        DispatcherTimer.RunOnce(() =>
        {
            var fadeOutTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(20)
            };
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
        // Используем динамический URL из ресурсов
        var url = (string?)Resources["CurrentDocsUrl"];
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
    
    private void Button_Click(object? sender, RoutedEventArgs e)
    {
        Resources["BtnText"] = "Нажато!";
        Resources["BtnColor"] = new SolidColorBrush(Colors.Red);
    }
}