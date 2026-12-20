using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Input;
using PosSystem.Wpf.Common;
using PosSystem.Core;
using PosSystem.Wpf.Services;

namespace PosSystem.Wpf.ViewModels;

public class ProductManagementViewModel : ObservableObject
{
    private readonly DataStore store;
    private readonly IDialogService dialogs;

    private string searchText = "";
    private Product? selectedProduct;
    private string statusMessage = "";

    private string stockToAdd = "";
    private string newProductName = "";
    private Category? newProductCategory;
    private string newProductPrice = "";
    private string newProductQuantity = "";
    private string newCategoryName = "";

    public ProductManagementViewModel(DataStore store, IDialogService dialogs)
    {
        this.store = store;
        this.dialogs = dialogs;

        // Own filtered view, sorted by category then name
        var view = new ListCollectionView(store.Products) { Filter = MatchesSearch };
        view.SortDescriptions.Add(new SortDescription(nameof(Product.Category), ListSortDirection.Ascending));
        view.SortDescriptions.Add(new SortDescription(nameof(Product.Name), ListSortDirection.Ascending));
        view.IsLiveSorting = true;
        view.LiveSortingProperties.Add(nameof(Product.Category));
        view.LiveSortingProperties.Add(nameof(Product.Name));
        Products = view;

        AddCategoryCommand = new AsyncRelayCommand(AddCategoryAsync);
        AddProductCommand = new AsyncRelayCommand(AddProductAsync);
        IncreaseStockCommand = new AsyncRelayCommand(IncreaseStockAsync, () => SelectedProduct != null);
        DeleteProductCommand = new AsyncRelayCommand(DeleteProductAsync, () => SelectedProduct != null);
        ClearSearchCommand = new RelayCommand(() => SearchText = "");
        EditProductCommand = new RelayCommand(p => EditProduct(p as Product));
    }

    // ---------- Grid ----------

    public ICollectionView Products { get; }

    public string SearchText
    {
        get => searchText;
        set
        {
            if (SetProperty(ref searchText, value ?? ""))
                Products.Refresh();
        }
    }

    // Row picked in the grid; Increase Stock and Delete apply to it
    public Product? SelectedProduct
    {
        get => selectedProduct;
        set => SetProperty(ref selectedProduct, value);
    }

    // Shared category list for the drop-down and the category chips
    public ObservableCollection<Category> Categories => store.Categories;

    // Green confirmation line under the grid
    public string StatusMessage
    {
        get => statusMessage;
        private set => SetProperty(ref statusMessage, value);
    }

    private bool MatchesSearch(object obj)
    {
        if (obj is not Product p) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;

        string text = SearchText.Trim();
        return p.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)
            || p.Category.Contains(text, StringComparison.CurrentCultureIgnoreCase);
    }


    public string StockToAdd { get => stockToAdd; set => SetProperty(ref stockToAdd, value ?? ""); }
    public string NewProductName { get => newProductName; set => SetProperty(ref newProductName, value ?? ""); }
    public Category? NewProductCategory { get => newProductCategory; set => SetProperty(ref newProductCategory, value); }
    public string NewProductPrice { get => newProductPrice; set => SetProperty(ref newProductPrice, value ?? ""); }
    public string NewProductQuantity { get => newProductQuantity; set => SetProperty(ref newProductQuantity, value ?? ""); }
    public string NewCategoryName { get => newCategoryName; set => SetProperty(ref newCategoryName, value ?? ""); }

    // ---------- Commands ----------

    public ICommand AddCategoryCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand IncreaseStockCommand { get; }
    public ICommand DeleteProductCommand { get; }
    public ICommand ClearSearchCommand { get; }

    // Run by double-clicking a row in the grid; the parameter is that row's product
    public ICommand EditProductCommand { get; }

    private void EditProduct(Product? product)
    {
        if (product == null) return;

        var editor = new EditProductViewModel(product, store, dialogs);
        dialogs.EditProduct(editor);   // waits until the window is closed

        switch (editor.Result)
        {
            case EditProductResult.Saved:
                SelectedProduct = product;
                StatusMessage = $"Product \"{product.Name}\" updated.";
                break;
            case EditProductResult.Deleted:
                SelectedProduct = null;
                StatusMessage = $"Product \"{product.Name}\" deleted.";
                break;
        }
    }

    private async Task AddCategoryAsync()
    {
        string name = NewCategoryName.Trim();

        if (name.Length == 0)
        {
            dialogs.ShowError("Enter a name for the category.");
            return;
        }

        if (store.FindCategory(name) != null)
        {
            dialogs.ShowError($"The category \"{name}\" already exists.");
            return;
        }

        try
        {
            var category = await store.AddCategoryAsync(name);

            NewCategoryName = "";
            NewProductCategory = category; // pre-select it in the Add Product form
            StatusMessage = $"Category \"{category.Name}\" added.";
        }
        catch (ApiException ex)
        {
            dialogs.ShowError(ex.Message, "Can't add category");
        }
    }

    private async Task AddProductAsync()
    {
        // Collect every problem and show them together
        var errors = new List<string>();
        string name = NewProductName.Trim();

        if (name.Length == 0)
            errors.Add("Enter a product name.");
        else if (store.Products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            errors.Add($"A product named \"{name}\" already exists.");

        if (NewProductCategory == null)
            errors.Add("Choose a category.");

        if (!decimal.TryParse(NewProductPrice.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal price) || price < 0)
            errors.Add("Price must be a number of 0 or more.");

        int quantity = 0;
        if (NewProductQuantity.Trim().Length > 0 &&
            (!int.TryParse(NewProductQuantity.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out quantity) || quantity < 0))
            errors.Add("Quantity must be a whole number of 0 or more (blank means 0).");

        if (errors.Count > 0)
        {
            dialogs.ShowError(string.Join("\n", errors), "Can't add product");
            return;
        }

        try
        {
            var product = await store.AddProductAsync(name, NewProductCategory!, Math.Round(price, 2), quantity);

            NewProductName = "";
            NewProductPrice = "";
            NewProductQuantity = "";
            SelectedProduct = product;
            StatusMessage = $"Product \"{product.Name}\" added with ID {product.Id}.";
        }
        catch (ApiException ex)
        {
            dialogs.ShowError(ex.Message, "Can't add product");
        }
    }

    private async Task IncreaseStockAsync()
    {
        var product = SelectedProduct;
        if (product == null)
        {
            dialogs.ShowError("Select a product in the list first.");
            return;
        }

        if (!int.TryParse(StockToAdd.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int amount) || amount <= 0)
        {
            dialogs.ShowError("Units to add must be a whole number greater than 0.");
            return;
        }

        try
        {
            await store.IncreaseStockAsync(product, amount);

            StockToAdd = "";
            StatusMessage = $"Added {amount} to \"{product.Name}\". New stock: {product.Quantity}.";
        }
        catch (ApiException ex)
        {
            dialogs.ShowError(ex.Message, "Can't add stock");
        }
    }

    private async Task DeleteProductAsync()
    {
        var product = SelectedProduct;
        if (product == null)
        {
            dialogs.ShowError("Select a product in the list first.");
            return;
        }

        if (!dialogs.Confirm($"Delete \"{product.Name}\"? Past sales keep their copy of it.", "Delete product"))
            return;

        try
        {
            await store.DeleteProductAsync(product);

            SelectedProduct = null;
            StatusMessage = $"Product \"{product.Name}\" deleted.";
        }
        catch (ApiException ex)
        {
            dialogs.ShowError(ex.Message, "Can't delete product");
        }
    }
}
