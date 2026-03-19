using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Metadata;
using System;
using System.Diagnostics;


namespace Graphics;

public partial class MainWindow : Window
{
    
    public MainWindow()
    {
        InitializeComponent();
        
        
    }
    private void Action1_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Действие 1 выполнено!";
    }

    private void Action2_Click(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Действие 2 выполнено!";
    }

    private void ToggleBoom_Click(object? sender, RoutedEventArgs e)
    {
        BoomText.IsVisible = !BoomText.IsVisible;
    }

    private void ToggleMessage_Click(object? sender, RoutedEventArgs e)
    {
        MessageText.IsVisible = !MessageText.IsVisible;
    }

    public void Click1(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Права и обязанности пользователяИспользуйте программу только в законных целях. Запрещено модифицировать, копировать или распространять без разрешения. Не использовать для незаконных действий.\nОграничение ответственностиМы не несем ответственности за убытки при использовании программы.\nОбновления и измененияМожем вносить изменения без предварительного уведомления.\nЗавершение использованияПри нарушении условий доступ прекращается.";
    }
    public void Click2(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = "Спасибо за ознакомление с соглашением!";
    }
}


