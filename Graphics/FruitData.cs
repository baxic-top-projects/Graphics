using System.ComponentModel;
using System.Reflection.Metadata;
using Avalonia.Controls;

namespace Graphics;

public class FruitData : INotifyPropertyChanged
{
    private string[] fruits = ["banana.jpg", "apple.jpg", "pear.jpg"];
    private string fruit = "apple";

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(int fruitid)
    {
        fruit = fruits[fruitid];
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(fruit)));
    }
}