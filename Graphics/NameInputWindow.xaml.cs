using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace Graphics;

public partial class NameInputWindow : Window
{
    public string PlayerName { get; private set; } = string.Empty;
    public bool IsConfirmed { get; private set; } = false;

    public NameInputWindow()
    {
        InitializeComponent();
    }

    private void StartGame_Click(object? sender, RoutedEventArgs e)
    {
        string name = NameTextBox.Text?.Trim() ?? "";
        
        if (string.IsNullOrWhiteSpace(name))
        {
            ErrorText.Text = "Пожалуйста, введите имя!";
            ErrorText.IsVisible = true;
            return;
        }
        
        PlayerName = name;
        IsConfirmed = true;
        Close();
    }
}