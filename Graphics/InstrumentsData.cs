using System.ComponentModel;
using System.Reflection.Metadata;
using Avalonia.Controls;

namespace Graphics;

public class InstrumentData : INotifyPropertyChanged
{
    private string[] instruments = ["guitar.jpg", "piano.jpg", "drums.jpg", "violin.jpg"];
    private string instrument = "guitar";

    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected void OnPropertyChanged(int instrumentId)
    {
        instrument = instruments[instrumentId];
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(instrument)));
    }
}