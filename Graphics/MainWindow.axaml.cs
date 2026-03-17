using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using Avalonia.Controls.Shapes;


namespace Graphics;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        var checkBox = this.FindControl<CheckBox>("DataCheckBox");
        if (checkBox != null)
        {
            checkBox.AddHandler(CheckBox.IsCheckedChangedEvent, OnDataCheckBoxChanged);
        }
    }

    private void OnDataCheckBoxChanged(object? sender, RoutedEventArgs e)
    {
        var messageText = this.FindControl<TextBlock>("MessageText");
        var checkBox = this.FindControl<CheckBox>("DataCheckBox");
        
        if (messageText != null && checkBox != null)
        {
            messageText.IsVisible = checkBox.IsChecked == true;
        }
    }

    private void ChangeColor_Click(object sender, RoutedEventArgs e)
    {
        var circle = this.FindControl<Ellipse>("MyCircle");
        if (circle != null)
        {
            var random = new Random();
            var color = Color.FromRgb(
                (byte)random.Next(256),
                (byte)random.Next(256),
                (byte)random.Next(256));
            
            circle.Fill = new SolidColorBrush(color);
        }
    }

    private void MoveCircle_Click(object sender, RoutedEventArgs e)
    {
        var circle = this.FindControl<Ellipse>("MyCircle");
        if (circle != null)
        {
            var random = new Random();
            Canvas.SetLeft(circle, random.Next(-100, 100));
            Canvas.SetTop(circle, random.Next(-100, 100));
        }
    }


    private void NewButton_Click(object sender, RoutedEventArgs e)
    {
        var boomText = this.FindControl<TextBlock>("BoomText");
        if (boomText != null)
        {
            boomText.IsVisible = true;
        }
    }
}

    
    
        

    

