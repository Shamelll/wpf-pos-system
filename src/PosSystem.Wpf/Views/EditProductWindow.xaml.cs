using System.Windows;
using PosSystem.Wpf.ViewModels;

namespace PosSystem.Wpf.Views;

public partial class EditProductWindow : Window
{
    public EditProductWindow(EditProductViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        // The view model decides when to close (after a successful save or delete, or Cancel)
        viewModel.CloseRequested += (_, _) => Close();
    }
}
