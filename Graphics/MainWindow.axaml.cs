using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using System;
using System.Diagnostics;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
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

    // Для динамической смены темы
    private bool _isDarkTheme = true;
    
    // Для динамических ресурсов
    private readonly HttpClient _httpClient = new();
    private DynamicResources _dynamicResources = new();

    public MainWindow()
    {
        InitializeComponent();

        // Подписываемся на событие загрузки окна
        this.Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object? sender, RoutedEventArgs e)
    {
        // Динамически обновляем информацию о версии
        UpdateVersionInfo();

        // Загружаем динамические ресурсы из интернета
        await LoadDynamicResourcesAsync();
        
        // Обновляем все URL из загруженных ресурсов
        UpdateUrlsFromDynamicResources();

        // Запускаем таймер для демонстрации динамического обновления ресурсов
        var timer = new System.Timers.Timer(10000); // Обновляем каждые 10 секунд
        timer.Elapsed += (s, e) =>
        {
            // Используем Dispatcher для обновления UI из другого потока
            Avalonia.Threading.Dispatcher.UIThread.Post(() => { UpdateDynamicStatus(); });
        };
        timer.Start();
        
        // Запускаем таймер для периодической проверки обновлений ресурсов (раз в час)
        var updateTimer = new System.Timers.Timer(3600000); // 1 час
        updateTimer.Elapsed += async (s, e) =>
        {
            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
            {
                await RefreshDynamicResourcesAsync();
            });
        };
        updateTimer.Start();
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
        var buildDate = System.IO.File.GetLastWriteTime(System.Reflection.Assembly.GetExecutingAssembly().Location);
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

    /// <summary>
    /// Загружает динамические ресурсы из внешнего источника (GitHub)
    /// </summary>
    private async Task LoadDynamicResourcesAsync()
    {
        try
        {
            // Основной источник ресурсов (можно заменить на свой)
            var resourceUrl = "https://raw.githubusercontent.com/nikita29a/FreeProxyList/main/dynamic_resources.json";
            
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("GraphicsApp/1.0");
            var json = await _httpClient.GetStringAsync(resourceUrl);
            
            _dynamicResources = JsonSerializer.Deserialize<DynamicResources>(json) ?? new DynamicResources();
            
            // Сохраняем время последнего обновления
            _dynamicResources.LastLocalUpdate = DateTime.Now;
            
            // Обновляем ресурсы в приложении
            UpdateUrlsFromDynamicResources();
            
            // Показываем сообщение об успешной загрузке
            InputTextBox.Text = $"✅ Динамические ресурсы загружены!\n📅 Обновлено: {_dynamicResources.LastUpdated}\n📚 Версия: {_dynamicResources.Version}";
        }
        catch (Exception ex)
        {
            // Если не удалось загрузить, используем резервные URL
            SetFallbackResources();
            Console.WriteLine($"Ошибка загрузки динамических ресурсов: {ex.Message}");
            InputTextBox.Text = "⚠️ Не удалось загрузить динамические ресурсы. Используются резервные URL.";
        }
    }

    /// <summary>
    /// Принудительное обновление динамических ресурсов
    /// </summary>
    private async Task RefreshDynamicResourcesAsync()
    {
        try
        {
            var oldVersion = _dynamicResources.Version;
            await LoadDynamicResourcesAsync();
            
            if (oldVersion != _dynamicResources.Version)
            {
                // Если версия изменилась, показываем уведомление
                InputTextBox.Text = $"🔄 Ресурсы обновлены!\nСтарая версия: {oldVersion}\nНовая версия: {_dynamicResources.Version}";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка обновления ресурсов: {ex.Message}");
        }
    }

    /// <summary>
    /// Обновляет все URL в ресурсах приложения из динамических данных
    /// </summary>
    private void UpdateUrlsFromDynamicResources()
    {
        // Обновляем URL документации
        if (!string.IsNullOrEmpty(_dynamicResources.DocsUrl))
            this.Resources["CurrentDocsUrl"] = _dynamicResources.DocsUrl;
            
        // Обновляем URL поддержки
        if (!string.IsNullOrEmpty(_dynamicResources.SupportUrl))
            this.Resources["CurrentSupportUrl"] = _dynamicResources.SupportUrl;
            
        // Обновляем URL обновлений
        if (!string.IsNullOrEmpty(_dynamicResources.UpdateUrl))
            this.Resources["CurrentUpdateUrl"] = _dynamicResources.UpdateUrl;
            
        // Обновляем URL Telegram канала
        if (!string.IsNullOrEmpty(_dynamicResources.TelegramChannel))
            this.Resources["TelegramChannel"] = _dynamicResources.TelegramChannel;
            
        // Обновляем список прокси-источников
        if (_dynamicResources.ProxySources?.Count > 0)
            this.Resources["ProxySources"] = _dynamicResources.ProxySources;
            
        // Обновляем информацию о разработчике
        if (!string.IsNullOrEmpty(_dynamicResources.DeveloperName))
            this.Resources["DeveloperName"] = _dynamicResources.DeveloperName;
            
        // Обновляем версию приложения из динамических данных
        if (!string.IsNullOrEmpty(_dynamicResources.AppVersion))
            this.Resources["AppVersion"] = $"Graphics {_dynamicResources.AppVersion}";
    }

    /// <summary>
    /// Устанавливает резервные URL на случай недоступности динамических ресурсов
    /// </summary>
    private void SetFallbackResources()
    {
        _dynamicResources = new DynamicResources
        {
            DocsUrl = "https://telegra.ph/Kak-polzovatsya-FPL-04-04",
            SupportUrl = "https://github.com/nikita29a/FreeProxyList/issues",
            UpdateUrl = "https://github.com/nikita29a/FreeProxyList/releases",
            TelegramChannel = "https://t.me/freeproxylist_channel",
            Version = "fallback",
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd"),
            ProxySources = new System.Collections.Generic.List<string>
            {
                "https://github.com/nikita29a/FreeProxyList/raw/refs/heads/main/mirror/1.txt",
                "https://raw.githubusercontent.com/rtwo2/FastNodes/main/sub/Best-Results/top500.txt",
                "https://raw.githubusercontent.com/Ian-Lusule/Proxies/main/proxies/http.txt"
            }
        };
        
        UpdateUrlsFromDynamicResources();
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

    private async void UpdateUrls_Click(object? sender, RoutedEventArgs e)
    {
        // Принудительное обновление URL из динамических ресурсов
        await RefreshDynamicResourcesAsync();
        
        var newDocsUrl = (string)this.Resources["CurrentDocsUrl"];
        var newSupportUrl = (string)this.Resources["CurrentSupportUrl"];
        var telegramChannel = (string)this.Resources["TelegramChannel"];

        InputTextBox.Text = $"✅ URL-адреса обновлены!\n📚 Документация: {newDocsUrl}\n🆘 Поддержка: {newSupportUrl}\n📱 Telegram: {telegramChannel}\n🔄 Версия ресурсов: {_dynamicResources.Version}";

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
    /// Открывает прокси-источники в браузере
    /// </summary>
    private async void OpenProxySources_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Получаем список прокси-источников
            var proxySources = this.Resources["ProxySources"] as System.Collections.Generic.List<string>;
            
            if (proxySources != null && proxySources.Count > 0)
            {
                // Открываем первый доступный источник
                var url = proxySources[0];
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
                
                InputTextBox.Text = $"🌐 Открыт прокси-источник:\n{url}\n\nДоступно источников: {proxySources.Count}";
            }
            else
            {
                // Если список пуст, открываем GitHub репозиторий
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/nikita29a/FreeProxyList",
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            InputTextBox.Text = $"❌ Ошибка: {ex.Message}";
        }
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
        var version = (string)this.Resources["AppVersion"];
        var buildDate = (string)this.Resources["AppBuildDate"];
        var developer = (string)this.Resources["DeveloperName"];
        var resourcesVersion = _dynamicResources.Version;

        InputTextBox.Text =
            $"Graphics — приложение на Avalonia UI\n" +
            $"Версия: {version}\n" +
            $"Дата сборки: {buildDate}\n" +
            $"Разработчик: {developer}\n" +
            $"Платформа: .NET\n" +
            $"Версия ресурсов: {resourcesVersion}\n" +
            $"Последнее обновление: {_dynamicResources.LastUpdated}";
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

    private async void OpenDocs_Click(object sender, RoutedEventArgs e)
    {
        // Используем динамический URL из ресурсов
        var url = (string)Resources["CurrentDocsUrl"];
        
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
            
            // Логируем открытие документации
            Console.WriteLine($"Открыта документация: {url}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при открытии ссылки: {ex.Message}");
            
            // Показываем сообщение об ошибке
            InputTextBox.Text = $"❌ Не удалось открыть ссылку: {url}\nОшибка: {ex.Message}\n\nПроверьте интернет-соединение.";
            
            // Пробуем открыть резервную ссылку
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/nikita29a/FreeProxyList",
                    UseShellExecute = true
                });
            }
            catch
            {
                // Игнорируем
            }
        }
    }
}

/// <summary>
/// Класс для хранения динамических ресурсов
/// </summary>
public class DynamicResources
{
    public string Version { get; set; } = "1.0.0";
    public string LastUpdated { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
    public string DocsUrl { get; set; } = "";
    public string SupportUrl { get; set; } = "";
    public string UpdateUrl { get; set; } = "";
    public string TelegramChannel { get; set; } = "";
    public string DeveloperName { get; set; } = "Graphics Team";
    public string AppVersion { get; set; } = "";
    public System.Collections.Generic.List<string> ProxySources { get; set; } = new();
    public DateTime LastLocalUpdate { get; set; } = DateTime.Now;
}