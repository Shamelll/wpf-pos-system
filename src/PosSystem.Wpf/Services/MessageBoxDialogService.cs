using System.Windows;
using PosSystem.Wpf.ViewModels;
using PosSystem.Wpf.Views;

namespace PosSystem.Wpf.Services;

public class MessageBoxDialogService : IDialogService
{
    public void ShowInfo(string message, string title = "POS System") =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

    public void ShowError(string message, string title = "Error") =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);

    public bool Confirm(string message, string title = "Please confirm") =>
        MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    // Opens the edit window on top of the main window and waits until it's closed
    public void EditProduct(EditProductViewModel viewModel)
    {
        var window = new EditProductWindow(viewModel) { Owner = Application.Current.MainWindow };
        window.ShowDialog();
    }
}
