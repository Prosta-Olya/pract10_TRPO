using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class SystemState : INotifyPropertyChanged
{
    private string _current = "";
    public string Current
    {
        get => _current;
        set
        {
            if (_current != value)
            {
                _current = value;
                OnPropertyChanged();
            }
        }
    }
    public SystemState()
	{
	}
    public event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChanged([CallerMemberName] string? propName =
    null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
