using Assignment4Modified.Common;
using Assignment4Modified.Services;

namespace Assignment4Modified.ViewModels;

// Root view model, set as the DataContext of MainWindow.
// All three tabs share the same DataStore and IDialogService.
public class MainViewModel : ObservableObject
{
    public MainViewModel(DataStore store, IDialogService dialogs, string dataDirectory)
    {
        DataDirectory = dataDirectory;

        Sales = new SalesViewModel(store, dialogs);
        ProductManagement = new ProductManagementViewModel(store, dialogs);
        History = new HistoryViewModel(store);
    }

    public SalesViewModel Sales { get; }
    public ProductManagementViewModel ProductManagement { get; }
    public HistoryViewModel History { get; }

    // Path of the CSV folder. Currently not displayed anywhere.
    public string DataDirectory { get; }
}
