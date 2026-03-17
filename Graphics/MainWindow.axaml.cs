using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Graphics;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataCheckBox.AddHandler(CheckBox.IsCheckedChangedEvent, OnDataCheckBoxChanged);
    }

    private void OnDataCheckBoxChanged(object? sender, RoutedEventArgs e)
    {
        var messageText = this.FindControl<Avalonia.Controls.TextBlock>("MessageText");
        if (messageText != null)
        {
            messageText.IsVisible = DataCheckBox.IsChecked == true;
        }
    }
}
