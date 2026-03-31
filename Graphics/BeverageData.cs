using System.ComponentModel;
using System.Reflection.Metadata;
using Avalonia.Controls;

namespace Graphics;

public class BeverageData : INotifyPropertyChanged
{
    private string[] beverages = ["coffee.jpg", "tea.jpg", "juice.jpg", "soda.jpg"];
    private string beverage = "coffee";

    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected void OnPropertyChanged(int beverageId)
    {
        beverage = beverages[beverageId];
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(beverage)));
    }
}