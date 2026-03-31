using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Graphics;

public partial class LeaderboardWindow : Window
{
    private ScoreManager scoreManager;
    
    public LeaderboardWindow()
    {
        InitializeComponent();
        scoreManager = new ScoreManager();
        LoadLeaderboard();
    }
    
    private void LoadLeaderboard()
    {
        // Очищаем панель
        LeaderboardPanel.Children.Clear();
        
        // Получаем топ-10 результатов
        var topScores = scoreManager.GetTopScores(10);
        
        if (!topScores.Any())
        {
            // Если нет результатов
            var emptyText = new TextBlock
            {
                Text = "Пока нет результатов 😢\nСыграйте в игру и установите рекорд!",
                FontSize = 16,
                Foreground = new SolidColorBrush(Colors.Gray),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                TextAlignment = Avalonia.Media.TextAlignment.Center,
                Margin = new Thickness(20)
            };
            LeaderboardPanel.Children.Add(emptyText);
            return;
        }
        
        // Заголовки таблицы
        var headerBorder = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#3d3d5c")),
            CornerRadius = new CornerRadius(6),
            Margin = new Thickness(0, 0, 0, 5),
            Padding = new Thickness(10)
        };
        
        var headerGrid = new Grid();
        headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        
        var rankHeader = new TextBlock
        {
            Text = "Место",
            FontSize = 16,
            FontWeight = FontWeight.Bold,
            Foreground = new SolidColorBrush(Colors.Gold),
            Width = 60
        };
        Grid.SetColumn(rankHeader, 0);
        
        var nameHeader = new TextBlock
        {
            Text = "Игрок",
            FontSize = 16,
            FontWeight = FontWeight.Bold,
            Foreground = new SolidColorBrush(Colors.Gold)
        };
        Grid.SetColumn(nameHeader, 1);
        
        var scoreHeader = new TextBlock
        {
            Text = "Счёт",
            FontSize = 16,
            FontWeight = FontWeight.Bold,
            Foreground = new SolidColorBrush(Colors.Gold),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Width = 80
        };
        Grid.SetColumn(scoreHeader, 2);
        
        headerGrid.Children.Add(rankHeader);
        headerGrid.Children.Add(nameHeader);
        headerGrid.Children.Add(scoreHeader);
        headerBorder.Child = headerGrid;
        LeaderboardPanel.Children.Add(headerBorder);
        
        // Добавляем каждый результат
        int rank = 1;
        foreach (var score in topScores)
        {
            var entryBorder = new Border
            {
                Background = new SolidColorBrush(Color.Parse("#2d2d44")),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(0, 0, 0, 5),
                Padding = new Thickness(10)
            };
            
            var entryGrid = new Grid();
            entryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            entryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            entryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            
            // Место
            var rankText = new TextBlock
            {
                Text = GetRankIcon(rank),
                FontSize = 16,
                FontWeight = FontWeight.Bold,
                Foreground = GetRankColor(rank),
                Width = 60,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
            Grid.SetColumn(rankText, 0);
            
            // Имя
            var nameText = new TextBlock
            {
                Text = score.Key,
                FontSize = 14,
                Foreground = new SolidColorBrush(Colors.White),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
            Grid.SetColumn(nameText, 1);
            
            // Счёт
            var scoreText = new TextBlock
            {
                Text = score.Value.ToString(),
                FontSize = 16,
                FontWeight = FontWeight.Bold,
                Foreground = new SolidColorBrush(Colors.LightGreen),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
                Width = 80,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
            Grid.SetColumn(scoreText, 2);
            
            entryGrid.Children.Add(rankText);
            entryGrid.Children.Add(nameText);
            entryGrid.Children.Add(scoreText);
            entryBorder.Child = entryGrid;
            LeaderboardPanel.Children.Add(entryBorder);
            
            rank++;
        }
    }
    
    private string GetRankIcon(int rank)
    {
        return rank switch
        {
            1 => "🥇 1",
            2 => "🥈 2",
            3 => "🥉 3",
            _ => $"{rank}"
        };
    }
    
    private SolidColorBrush GetRankColor(int rank)
    {
        return rank switch
        {
            1 => new SolidColorBrush(Colors.Gold),
            2 => new SolidColorBrush(Colors.Silver),
            3 => new SolidColorBrush(Color.Parse("#CD7F32")), // Bronze
            _ => new SolidColorBrush(Colors.White)
        };
    }
    
    private void CloseButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}