using System.ComponentModel;

namespace Graphics;

public class FruitData : INotifyPropertyChanged
{
    private string[] fruits = ["banana", "apple", "pear"];
    private string fruit = "apple";

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(int fruitid)
    {
        fruit = fruits[fruitid];
    }
}