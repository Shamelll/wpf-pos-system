using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using PosSystem.Wpf.Services;
using PosSystem.Wpf.ViewModels;
using PosSystem.Wpf.Views;

namespace PosSystem.Wpf;

public partial class App : Application
{
    // Where PosSystem.Api is running (the "http" profile in its launchSettings.json)
    private const string ApiAddress = "http://localhost:5017/";

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 1. Format bindings in the user's regional settings (StringFormat=C shows the local currency)
        var language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement), new FrameworkPropertyMetadata(language));
        // Text elements such as <Run> are not FrameworkElements and need the same override
        FrameworkContentElement.LanguageProperty.OverrideMetadata(
            typeof(System.Windows.Documents.TextElement), new FrameworkPropertyMetadata(language));

        var dialogs = new MessageBoxDialogService();

        // 2. API client and the shared store, then load everything from the API
        var api = new PosApiClient(ApiAddress);
        var store = new DataStore(api);
        try
        {
            await store.LoadAsync();
        }
        catch (ApiException ex)
        {
            dialogs.ShowError($"The data could not be loaded from {ApiAddress}.\n\n{ex.Message}", "POS System");
            Shutdown(1);
            return;
        }

        // 3. Root view model
        var mainViewModel = new MainViewModel(store, dialogs);

        // 4. Main window
        var window = new MainWindow { DataContext = mainViewModel };
        MainWindow = window;
        window.Show();
    }
}
