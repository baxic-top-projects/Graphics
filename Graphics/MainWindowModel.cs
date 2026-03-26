using System.ComponentModel;
using System.Collections.ObjectModel;

namespace Graphics;

public class MainWindowModel : INotifyPropertyChanged
{
    private int counter = 0;
    private string inputText = "";
    private bool isBoomVisible = false;
    private ObservableCollection<string> dynamicButtons = new();

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => 
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public int Counter
    {
        get => counter;
        set { counter = value; OnPropertyChanged(nameof(Counter)); OnPropertyChanged(nameof(CounterText)); }
    }
    
    public string CounterText => $"Счетчик: {Counter}";
    
    public string InputText
    {
        get => inputText;
        set { inputText = value; OnPropertyChanged(nameof(InputText)); }
    }
    
    public bool IsBoomVisible
    {
        get => isBoomVisible;
        set { isBoomVisible = value; OnPropertyChanged(nameof(IsBoomVisible)); }
    }
    
    public ObservableCollection<string> DynamicButtons
    {
        get => dynamicButtons;
        set { dynamicButtons = value; OnPropertyChanged(nameof(DynamicButtons)); }
    }

    public MainWindowModel()
    {
        dynamicButtons.Add("Кнопка 1");
        dynamicButtons.Add("Кнопка 2");
        dynamicButtons.Add("Кнопка 3");
    }
    
    public void IncrementCounter(int val = 1) => Counter += val;
    public void ResetCounter() => Counter = 0;
    public void ToggleBoom() => IsBoomVisible = !IsBoomVisible;
    public void AddButton(string text) => DynamicButtons.Add(text);
}