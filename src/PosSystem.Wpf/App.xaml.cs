using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using Assignment4Modified.Services;
using Assignment4Modified.ViewModels;
using Assignment4Modified.Views;

namespace Assignment4Modified;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 1. Format bindings in the user's regional settings (StringFormat=C shows the local currency)
        var language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement), new FrameworkPropertyMetadata(language));
        // Text elements such as <Run> are not FrameworkElements and need the same override
        FrameworkContentElement.LanguageProperty.OverrideMetadata(
            typeof(System.Windows.Documents.TextElement), new FrameworkPropertyMetadata(language));

        // 2. Data folder next to PosSystem.exe
        string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");

        var dialogs = new MessageBoxDialogService();

        // 3. Data service (seeds sample data on first run) and the shared store (loads everything)
        DataStore store;
        try
        {
            store = new DataStore(new CsvDataService(dataDirectory));
        }
        catch (Exception ex)
        {
            dialogs.ShowError($"The data in {dataDirectory} could not be loaded.\n\n{ex.Message}", "POS System");
            Shutdown(1);
            return;
        }

        // 4. Root view model
        var mainViewModel = new MainViewModel(store, dialogs, dataDirectory);

        // 5. Main window
        var window = new MainWindow { DataContext = mainViewModel };
        MainWindow = window;
        window.Show();
    }
}
