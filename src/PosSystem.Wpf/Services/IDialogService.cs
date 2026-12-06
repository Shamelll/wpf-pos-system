namespace Assignment4Modified.Services;

// Lets view models talk to the user without referencing WPF.
public interface IDialogService
{
    void ShowInfo(string message, string title = "POS System");

    void ShowError(string message, string title = "Error");

    // Returns true for Yes
    bool Confirm(string message, string title = "Please confirm");
}
