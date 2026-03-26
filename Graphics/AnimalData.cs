using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Graphics;

public class AnimalData : INotifyPropertyChanged
{
    private string[] animals = ["🐕 Собака", "🐱 Кошка", "🐭 Мышь", "🐹 Хомяк", "🐰 Кролик", "🦊 Лиса", "🐻 Медведь", "🐼 Панда"];
    private string _currentAnimal = "🐱 Кошка";
    private int _currentIndex = 1;
    private int _clickCount = 0;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string CurrentAnimal
    {
        get => _currentAnimal;
        set
        {
            if (_currentAnimal != value)
            {
                _currentAnimal = value;
                OnPropertyChanged();
            }
        }
    }

    public int CurrentIndex
    {
        get => _currentIndex;
        set
        {
            if (_currentIndex != value)
            {
                _currentIndex = value;
                OnPropertyChanged();
            }
        }
    }

    public int ClickCount
    {
        get => _clickCount;
        set
        {
            if (_clickCount != value)
            {
                _clickCount = value;
                OnPropertyChanged();
            }
        }
    }

    public string[] AnimalsList => animals;

    public void SetAnimalById(int animalId)
    {
        if (animalId >= 0 && animalId < animals.Length)
        {
            CurrentIndex = animalId;
            CurrentAnimal = animals[animalId];
        }
    }

    public void SetRandomAnimal()
    {
        Random random = new Random();
        int newIndex = random.Next(animals.Length);
        SetAnimalById(newIndex);
    }

    public void NextAnimal()
    {
        int newIndex = (CurrentIndex + 1) % animals.Length;
        SetAnimalById(newIndex);
    }

    public void PreviousAnimal()
    {
        int newIndex = (CurrentIndex - 1 + animals.Length) % animals.Length;
        SetAnimalById(newIndex);
    }

    public bool RemoveRandomAnimal()
    {
        if (animals.Length <= 1)
            return false;

        Random random = new Random();
        int indexToRemove = random.Next(animals.Length);
        string removedAnimal = animals[indexToRemove];
        
        var newAnimals = new List<string>(animals);
        newAnimals.RemoveAt(indexToRemove);
        animals = newAnimals.ToArray();
        
        if (CurrentAnimal == removedAnimal)
        {
            SetRandomAnimal();
        }
        
        OnPropertyChanged(nameof(AnimalsList));
        return true;
    }

    public int GetAnimalsCount() => animals.Length;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}