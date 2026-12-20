using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using PosSystem.Core;
using PosSystem.Wpf.Common;
using PosSystem.Wpf.Services;

namespace PosSystem.Wpf.ViewModels;

// What the edit window ended with, so the Product Management tab can show a status line
public enum EditProductResult
{
    Cancelled,
    Saved,
    Deleted
}

// View model for the window that opens when a product is double-clicked.
// Name, category and price can be changed; stock can't (use Add stock or a sale).
public class EditProductViewModel : ObservableObject
{
    private readonly DataStore store;
    private readonly IDialogService dialogs;

    private string name;
    private Category? selectedCategory;
    private string price;

    public EditProductViewModel(Product product, DataStore store, IDialogService dialogs)
    {
        Product = product;
        this.store = store;
        this.dialogs = dialogs;

        // Start with the product's current values
        name = product.Name;
        selectedCategory = store.Categories.FirstOrDefault(
            c => c.Name.Equals(product.Category, StringComparison.OrdinalIgnoreCase));
        price = product.Price.ToString("0.00", CultureInfo.CurrentCulture);

        SaveCommand = new AsyncRelayCommand(SaveAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync);
        CancelCommand = new RelayCommand(() => Close(EditProductResult.Cancelled));
    }

    public Product Product { get; }

    public string Title => $"Edit product #{Product.Id}";

    public ObservableCollection<Category> Categories => store.Categories;

    public string Name
    {
        get => name;
        set => SetProperty(ref name, value ?? "");
    }

    public Category? SelectedCategory
    {
        get => selectedCategory;
        set => SetProperty(ref selectedCategory, value);
    }

    public string Price
    {
        get => price;
        set => SetProperty(ref price, value ?? "");
    }

    public EditProductResult Result { get; private set; } = EditProductResult.Cancelled;

    // The window listens to this and closes itself
    public event EventHandler? CloseRequested;

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task SaveAsync()
    {
        // Same checks as the Add product form, shown together
        var errors = new List<string>();
        string newName = Name.Trim();

        if (newName.Length == 0)
            errors.Add("Enter a product name.");
        else if (store.Products.Any(p => p != Product && p.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
            errors.Add($"Another product is already named \"{newName}\".");

        if (SelectedCategory == null)
            errors.Add("Choose a category.");

        if (!decimal.TryParse(Price.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal newPrice) || newPrice < 0)
            errors.Add("Price must be a number of 0 or more.");

        if (errors.Count > 0)
        {
            dialogs.ShowError(string.Join("\n", errors), "Can't save product");
            return;
        }

        try
        {
            await store.UpdateProductAsync(Product, newName, SelectedCategory!, Math.Round(newPrice, 2));
            Close(EditProductResult.Saved);
        }
        catch (ApiException ex)
        {
            dialogs.ShowError(ex.Message, "Can't save product");
        }
    }

    private async Task DeleteAsync()
    {
        if (!dialogs.Confirm($"Delete \"{Product.Name}\"? Past sales keep their copy of it.", "Delete product"))
            return;

        try
        {
            await store.DeleteProductAsync(Product);
            Close(EditProductResult.Deleted);
        }
        catch (ApiException ex)
        {
            dialogs.ShowError(ex.Message, "Can't delete product");
        }
    }

    private void Close(EditProductResult result)
    {
        Result = result;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }
}
