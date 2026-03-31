using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Collections.Generic;

namespace Graphics;

public partial class CatchGameWindow : Window
{
    private const int PaddleWidth = 80;
    private const int PaddleHeight = 15;
    private const int PaddleY = 450; // фиксированная позиция платформы

    private const int StarSize = 25;

    private int gameWidth = 460;
    private int gameHeight = 500;

    private Rectangle paddle;
    private List<Rectangle> fallingStars = new List<Rectangle>();
    private int score = 0;
    private bool gameRunning = true;

    private DispatcherTimer gameTimer;
    private Random random = new Random();

    public CatchGameWindow()
    {
        InitializeComponent();
        InitializeGame();
    }

    private void InitializeGame()
    {
        GameCanvas.Children.Clear();
        fallingStars.Clear();

        // Убедимся, что размеры Canvas корректны
        gameWidth = (int)GameCanvas.Width;
        gameHeight = (int)GameCanvas.Height;
        if (gameWidth == 0 || gameHeight == 0)
        {
            gameWidth = 460;
            gameHeight = 500;
        }

        // Создаём платформу (зелёная, хорошо видна)
        paddle = new Rectangle
        {
            Width = PaddleWidth,
            Height = PaddleHeight,
            Fill = new SolidColorBrush(Colors.LimeGreen),
            Stroke = new SolidColorBrush(Colors.DarkGreen),
            StrokeThickness = 2
        };
        Canvas.SetLeft(paddle, (gameWidth - PaddleWidth) / 2);
        Canvas.SetTop(paddle, PaddleY);
        GameCanvas.Children.Add(paddle);

        score = 0;
        UpdateScoreDisplay();
        gameRunning = true;
        GameOverText.IsVisible = false;

        // Сразу создаём несколько звёзд, чтобы было видно
        SpawnStar();
        SpawnStar();

        // Запускаем таймер
        gameTimer = new DispatcherTimer();
        gameTimer.Interval = TimeSpan.FromMilliseconds(50);
        gameTimer.Tick += (s, e) => GameTick();
        gameTimer.Start();

        Title = "Игра запущена";
    }

    private void GameTick()
    {
        if (!gameRunning) return;

        // 1. Движение звёзд и проверка столкновений
        for (int i = fallingStars.Count - 1; i >= 0; i--)
        {
            var star = fallingStars[i];
            double top = Canvas.GetTop(star);
            top += 8;                     // ↑ скорость падения увеличена (было 4)
            Canvas.SetTop(star, top);

            // Проверка, достигла ли звезда уровня платформы
            if (top + StarSize >= PaddleY && top <= PaddleY + PaddleHeight)
            {
                double starLeft = Canvas.GetLeft(star);
                double paddleLeft = Canvas.GetLeft(paddle);

                if (starLeft + StarSize > paddleLeft && starLeft < paddleLeft + PaddleWidth)
                {
                    // Поймали звезду
                    GameCanvas.Children.Remove(star);
                    fallingStars.RemoveAt(i);
                    score++;
                    UpdateScoreDisplay();
                    continue; // переходим к следующей звезде
                }
            }

            // Если звезда упала ниже платформы — проигрыш
            if (top > gameHeight)
            {
                GameOver();
                return;
            }
        }

        // 2. Спавн новых звёзд (чаще и больше)
        //    - до 8 звёзд одновременно (было 5)
        //    - шанс появления выше: random.Next(0, 10) < 3 (раньше было 15 и 2)
        if (fallingStars.Count < 1 && random.Next(0, 10) < 3)
        {
            SpawnStar();
        }
    }

    private void SpawnStar()
    {
        var star = new Rectangle
        {
            Width = StarSize,
            Height = StarSize,
            Fill = new SolidColorBrush(Colors.Gold),
            Stroke = new SolidColorBrush(Colors.OrangeRed),
            StrokeThickness = 2
        };
        double x = random.Next(0, gameWidth - StarSize);
        Canvas.SetLeft(star, x);
        Canvas.SetTop(star, 0);
        GameCanvas.Children.Add(star);
        fallingStars.Add(star);
    }

    private void UpdateScoreDisplay()
    {
        ScoreText.Text = $"Счёт: {score}";
    }

    private void GameOver()
    {
        gameRunning = false;
        gameTimer.Stop();
        GameOverText.IsVisible = true;
        Title = "GAME OVER";
    }

    private void RestartGame()
    {
        gameTimer?.Stop();
        InitializeGame();
    }

    private void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!gameRunning) return;
    
        double step = 30; // скорость движения платформы
        double newLeft = Canvas.GetLeft(paddle);
    
        // Поддерживаем и стрелки, и клавиши A/D
        if (e.Key == Key.Left || e.Key == Key.A)
            newLeft -= step;
        else if (e.Key == Key.Right || e.Key == Key.D)
            newLeft += step;
        else
            return;
    
        // Ограничиваем движение границами Canvas
        newLeft = Math.Max(0, Math.Min(gameWidth - PaddleWidth, newLeft));
        Canvas.SetLeft(paddle, newLeft);
    }

    private void RestartButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RestartGame();
    }
}