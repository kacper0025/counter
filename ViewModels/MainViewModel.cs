using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CounterApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private int _count = 0;

    public int Count
    {
        get => _count;
        set
        {
            _count = value;
            OnPropertyChanged();
        }
    }

    public ICommand IncreaseCommand { get; }
    public ICommand DecreaseCommand { get; }

    public MainViewModel()
    {
        IncreaseCommand = new Command(() => Count++);
        DecreaseCommand = new Command(() => Count--);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}