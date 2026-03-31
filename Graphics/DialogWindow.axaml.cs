using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Threading.Tasks;

namespace Graphics;

public partial class DialogWindow : Window
{
    private string _userChoice = string.Empty;
    private TaskCompletionSource<string?>? _taskCompletionSource;
    
    public DialogWindow()
    {
        InitializeComponent();
    }
    
    public DialogWindow(string message) : this()
    {
        DialogMessage.Text = message;
    }
    
    public DialogWindow(string message, string title) : this(message)
    {
        DialogTitle.Text = title;
        Title = title;
    }
    
    public string UserChoice => _userChoice;
    
    // Метод для отображения диалога и ожидания результата
    public Task<string?> ShowDialogAsync(Window owner)
    {
        _taskCompletionSource = new TaskCompletionSource<string?>();
        this.ShowDialog(owner);
        return _taskCompletionSource.Task;
    }
    
    private void OkButton_Click(object? sender, RoutedEventArgs e)
    {
        _userChoice = "OK";
        ResultText.Text = "✅ Вы выбрали: OK";
        
        // Анимация исчезновения
        var fadeOutTimer = new Avalonia.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(20)
        };
        int opacity = 10;
        fadeOutTimer.Tick += (s, args) =>
        {
            opacity--;
            this.Opacity = opacity / 10.0;
            if (opacity <= 0)
            {
                fadeOutTimer.Stop();
                _taskCompletionSource?.SetResult("OK");
                Close();
            }
        };
        fadeOutTimer.Start();
    }
    
    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        _userChoice = "Cancel";
        ResultText.Text = "❌ Вы выбрали: Отмена";
        
        // Анимация исчезновения
        var fadeOutTimer = new Avalonia.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(20)
        };
        int opacity = 10;
        fadeOutTimer.Tick += (s, args) =>
        {
            opacity--;
            this.Opacity = opacity / 10.0;
            if (opacity <= 0)
            {
                fadeOutTimer.Stop();
                _taskCompletionSource?.SetResult("Cancel");
                Close();
            }
        };
        fadeOutTimer.Start();
    }
}