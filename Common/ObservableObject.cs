using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Assignment4Modified.Common;

// Base class for every model and view model the UI binds to.
// Implements INotifyPropertyChanged
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // [CallerMemberName] fills in the property name when called from a setter
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // Stores the value only if it changed, raises PropertyChanged, and returns true when something changed
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(name);
        return true;
    }
}
