using PosSystem.Wpf.ViewModels;

namespace PosSystem.Wpf.Services;

// Lets view models talk to the user without referencing WPF.
public interface IDialogService
{
    void ShowInfo(string message, string title = "POS System");

    void ShowError(string message, string title = "Error");

    // Returns true for Yes
    bool Confirm(string message, string title = "Please confirm");

    // Shows the edit-product window and returns when it's closed.
    // The view model's Result says whether it was saved, deleted or cancelled.
    void EditProduct(EditProductViewModel viewModel);
}
