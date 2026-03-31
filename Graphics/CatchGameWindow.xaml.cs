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
    private const int PaddleY = 450;

    private const int StarSize = 25;

    private int gameWidth = 460;
    private int gameHeight = 500;

    private Rectangle paddle;
    private List<Rectangle> fallingStars = new List<Rectangle>();
    private int score = 0;
    private bool gameRunning = true;

    private DispatcherTimer gameTimer;
    private Random random = new Random();
    
    // Данные игрока
    private string playerName = string.Empty;
    private int highScore = 0;
    private ScoreManager scoreManager;

    public CatchGameWindow(string playerName)
    {
        InitializeComponent();
        if (GameCanvas == null)
            throw new Exception("GameCanvas not found!");
            
        gameWidth = (int)GameCanvas.Width;
        gameHeight = (int)GameCanvas.Height;
        
        this.playerName = playerName;
        scoreManager = new ScoreManager();
        highScore = scoreManager.GetHighScore(playerName);
        
        InitializeGame();
        UpdateHighScoreDisplay();
    }

    private void InitializeGame()
    {
        GameCanvas.Children.Clear();
        fallingStars.Clear();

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

        // Создаём пару звёзд для начала
        SpawnStar();
        SpawnStar();

        gameTimer = new DispatcherTimer();
        gameTimer.Interval = TimeSpan.FromMilliseconds(50);
        gameTimer.Tick += (s, e) => GameTick();
        gameTimer.Start();
    }

    private void GameTick()
    {
        if (!gameRunning) return;

        for (int i = fallingStars.Count - 1; i >= 0; i--)
        {
            var star = fallingStars[i];
            double top = Canvas.GetTop(star);
            top += 12;
            Canvas.SetTop(star, top);

            if (top + StarSize >= PaddleY && top <= PaddleY + PaddleHeight)
            {
                double starLeft = Canvas.GetLeft(star);
                double paddleLeft = Canvas.GetLeft(paddle);

                if (starLeft + StarSize > paddleLeft && starLeft < paddleLeft + PaddleWidth)
                {
                    GameCanvas.Children.Remove(star);
                    fallingStars.RemoveAt(i);
                    score++;
                    UpdateScoreDisplay();
                    
                    // Проверяем рекорд при каждом увеличении счёта
                    if (score > highScore)
                    {
                        highScore = score;
                        UpdateHighScoreDisplay();
                    }
                    continue;
                }
            }

            if (top > gameHeight)
            {
                GameOver();
                return;
            }
        }

        if (fallingStars.Count < 1 && random.Next(0, 20) < 2)
        {
            SpawnStar();
        }
    }
    private async void ShowLeaderboard_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var leaderboardWindow = new LeaderboardWindow();
        await leaderboardWindow.ShowDialog(this);
    }

    private void SpawnStar()
    {
        var star = new Rectangle
        {
            Width = StarSize,
            Height = StarSize,
            Fill = new SolidColorBrush(Colors.Gold),
            Stroke = new SolidColorBrush(Colors.Orange),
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
    
    private void UpdateHighScoreDisplay()
    {
        // Добавляем отображение рекорда рядом со счётом
        if (ScoreText != null)
        {
            ScoreText.Text = $"Счёт: {score} | Рекорд: {highScore}";
        }
    }

    private void GameOver()
    {
        gameRunning = false;
        gameTimer.Stop();
        
        // Сохраняем рекорд
        bool isNewRecord = scoreManager.UpdateHighScore(playerName, score);
        
        string message = $"Игра окончена!\nВаш счёт: {score}\n";
        if (isNewRecord)
        {
            message += $"🎉 НОВЫЙ РЕКОРД! 🎉\n";
        }
        message += $"Ваш лучший результат: {highScore} очков";
        
        GameOverText.Text = message;
        GameOverText.IsVisible = true;
    }

    private void RestartGame()
    {
        gameTimer?.Stop();
        InitializeGame();
        UpdateHighScoreDisplay();
    }

    private void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!gameRunning) return;
        
        double step = 30;
        double newLeft = Canvas.GetLeft(paddle);
        
        if (e.Key == Key.Left || e.Key == Key.A)
            newLeft -= step;
        else if (e.Key == Key.Right || e.Key == Key.D)
            newLeft += step;
        else
            return;
        
        newLeft = Math.Max(0, Math.Min(gameWidth - PaddleWidth, newLeft));
        Canvas.SetLeft(paddle, newLeft);
    }

    private void RestartButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RestartGame();
    }
}