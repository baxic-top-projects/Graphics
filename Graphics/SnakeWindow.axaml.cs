using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.Generic;

namespace Graphics;

public partial class SnakeWindow : Window
{
    private const int CellSize = 20;
    private const int GridWidth = 30;
    private const int GridHeight = 25;
    
    private readonly List<Point> _snake = new();
    private Point _food;
    private Direction _direction = Direction.Right;
    private Direction _nextDirection = Direction.Right;
    private bool _isRunning;
    private bool _isPaused;
    private int _score;
    private int _highScore;
    private readonly Avalonia.Threading.DispatcherTimer _timer;
    
    private enum Direction { Up, Down, Left, Right }

    public SnakeWindow()
    {
        InitializeComponent();
        
        // Загрузка рекорда
        _highScore = 0;
        HighScoreText.Text = _highScore.ToString();
        
        // Таймер игры
        _timer = new Avalonia.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        _timer.Tick += (s, e) => GameLoop();
        
        // Обработка клавиш
        KeyDown += SnakeWindow_KeyDown;
    }

    private void SnakeWindow_KeyDown(object? sender, KeyEventArgs e)
    {
        // Перезапуск при проигрыше
        if (!_isRunning && GameOverMessage.IsVisible && e.Key == Key.Space)
        {
            GameOverMessage.IsVisible = false;
            StartGame();
            return;
        }

        // Запуск игры
        if (!_isRunning && e.Key == Key.Space)
        {
            StartGame();
            return;
        }

        switch (e.Key)
        {
            case Key.Up:
            case Key.W:
                if (_direction != Direction.Down) _nextDirection = Direction.Up;
                break;
            case Key.Down:
            case Key.S:
                if (_direction != Direction.Up) _nextDirection = Direction.Down;
                break;
            case Key.Left:
            case Key.A:
                if (_direction != Direction.Right) _nextDirection = Direction.Left;
                break;
            case Key.Right:
            case Key.D:
                if (_direction != Direction.Left) _nextDirection = Direction.Right;
                break;
            case Key.Space:
                TogglePause();
                break;
        }
    }

    private void StartButton_Click(object? sender, RoutedEventArgs e) => StartGame();
    
    private void PauseButton_Click(object? sender, RoutedEventArgs e) => TogglePause();
    
    private void StopButton_Click(object? sender, RoutedEventArgs e) => StopGame();
    
    private void RestartButton_Click(object? sender, RoutedEventArgs e)
    {
        GameOverMessage.IsVisible = false;
        StartGame();
    }

    private void StartGame()
    {
        _snake.Clear();
        _snake.Add(new Point(5, 12));
        _snake.Add(new Point(4, 12));
        _snake.Add(new Point(3, 12));
        
        _direction = Direction.Right;
        _nextDirection = Direction.Right;
        _score = 0;
        _isRunning = true;
        _isPaused = false;
        
        ScoreText.Text = "0";
        StartMessage.IsVisible = false;
        
        SpawnFood();
        Draw();
        
        _timer.Start();
    }

    private void TogglePause()
    {
        if (!_isRunning) return;
        
        _isPaused = !_isPaused;
        PauseButton.Content = _isPaused ? "▶️ Продолжить" : "⏸️ Пауза";
    }

    private void StopGame()
    {
        _isRunning = false;
        _isPaused = false;
        _timer.Stop();
        
        StartMessage.IsVisible = true;
        GameOverMessage.IsVisible = false;
        PauseButton.Content = "⏸️ Пауза";
        
        // Очистка поля
        if (GameCanvas is Canvas canvas)
        {
            canvas.Children.Clear();
        }
    }

    private void GameLoop()
    {
        if (_isPaused) return;
        
        _direction = _nextDirection;
        
        var head = _snake[0];
        var newHead = _direction switch
        {
            Direction.Up => new Point(head.X, head.Y - 1),
            Direction.Down => new Point(head.X, head.Y + 1),
            Direction.Left => new Point(head.X - 1, head.Y),
            Direction.Right => new Point(head.X + 1, head.Y),
            _ => head
        };

        // Проверка столкновений
        if (newHead.X < 0 || newHead.X >= GridWidth ||
            newHead.Y < 0 || newHead.Y >= GridHeight ||
            _snake.Contains(newHead))
        {
            GameOver();
            return;
        }

        _snake.Insert(0, newHead);

        // Проверка еды
        if (newHead == _food)
        {
            _score += 10;
            ScoreText.Text = _score.ToString();
            
            if (_score > _highScore)
            {
                _highScore = _score;
                HighScoreText.Text = _highScore.ToString();
            }
            
            SpawnFood();
        }
        else
        {
            _snake.RemoveAt(_snake.Count - 1);
        }

        Draw();
    }

    private void SpawnFood()
    {
        var random = new Random();
        do
        {
            _food = new Point(random.Next(GridWidth), random.Next(GridHeight));
        } while (_snake.Contains(_food));
    }

    private void Draw()
    {
        if (GameCanvas is not Canvas canvas) return;
        
        canvas.Children.Clear();

        // Рисуем сетку
        for (int x = 0; x <= GridWidth; x++)
        {
            var line = new Border
            {
                Width = 1,
                Height = GridHeight * CellSize,
                Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
            };
            Canvas.SetLeft(line, x * CellSize);
            Canvas.SetTop(line, 0);
            canvas.Children.Add(line);
        }
        
        for (int y = 0; y <= GridHeight; y++)
        {
            var line = new Border
            {
                Width = GridWidth * CellSize,
                Height = 1,
                Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
            };
            Canvas.SetLeft(line, 0);
            Canvas.SetTop(line, y * CellSize);
            canvas.Children.Add(line);
        }

        // Рисуем еду
        var food = new Border
        {
            Width = CellSize - 2,
            Height = CellSize - 2,
            Background = new SolidColorBrush(Color.Parse("#ff6b6b")),
            CornerRadius = new CornerRadius(CellSize / 2)
        };
        Canvas.SetLeft(food, _food.X * CellSize + 1);
        Canvas.SetTop(food, _food.Y * CellSize + 1);
        canvas.Children.Add(food);

        // Рисуем змейку
        for (int i = 0; i < _snake.Count; i++)
        {
            var segment = _snake[i];
            var isHead = i == 0;
            
            var body = new Border
            {
                Width = CellSize - 2,
                Height = CellSize - 2,
                CornerRadius = new CornerRadius(isHead ? 6 : 4)
            };
            Canvas.SetLeft(body, segment.X * CellSize + 1);
            Canvas.SetTop(body, segment.Y * CellSize + 1);

            if (isHead)
            {
                body.Background = new SolidColorBrush(Color.Parse("#00b894"));
                
                // Глаза
                var eyePanel = new Panel();
                var eyeSize = 4;
                
                var leftEye = new Border
                {
                    Width = eyeSize,
                    Height = eyeSize,
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(eyeSize / 2)
                };
                
                var rightEye = new Border
                {
                    Width = eyeSize,
                    Height = eyeSize,
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(eyeSize / 2)
                };
                
                eyePanel.Children.Add(leftEye);
                eyePanel.Children.Add(rightEye);
                
                var headContainer = new Panel();
                headContainer.Children.Add(body);
                headContainer.Children.Add(eyePanel);
                
                Canvas.SetLeft(headContainer, segment.X * CellSize + 1);
                Canvas.SetTop(headContainer, segment.Y * CellSize + 1);
                canvas.Children.Add(headContainer);
            }
            else
            {
                // Градиент для тела
                var intensity = Math.Max(0.4, 1.0 - (i / (double)_snake.Count) * 0.6);
                body.Background = new SolidColorBrush(
                    Color.FromRgb(
                        (byte)(0 * intensity),
                        (byte)(184 * intensity),
                        (byte)(148 * intensity)
                    )
                );
                canvas.Children.Add(body);
            }
        }
    }

    private void GameOver()
    {
        _isRunning = false;
        _timer.Stop();
        
        FinalScoreText.Text = $"Счёт: {_score}";
        GameOverMessage.IsVisible = true;
    }
}
