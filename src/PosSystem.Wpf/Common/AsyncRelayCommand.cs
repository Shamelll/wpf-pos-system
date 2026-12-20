using System.Windows.Input;

namespace PosSystem.Wpf.Common;

// Like RelayCommand, but for actions that await something (e.g. an API call).
// While the action is running the command is disabled, so a double-click
// can't send the same request twice (e.g. two identical sales).
public class AsyncRelayCommand : ICommand
{
    private readonly Func<Task> execute;
    private readonly Func<bool>? canExecute;
    private bool isRunning;

    public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
    {
        this.execute = execute;
        this.canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => !isRunning && (canExecute?.Invoke() ?? true);

    // ICommand.Execute must return void, so this is "async void".
    // That's OK here because the action catches its own errors.
    public async void Execute(object? parameter)
    {
        isRunning = true;
        CommandManager.InvalidateRequerySuggested();   // grey out the button now
        try
        {
            await execute();
        }
        finally
        {
            isRunning = false;
            CommandManager.InvalidateRequerySuggested();   // enable it again
        }
    }
}