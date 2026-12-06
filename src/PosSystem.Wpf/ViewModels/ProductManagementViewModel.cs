using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Input;
using Assignment4Modified.Common;
using Assignment4Modified.Models;
using Assignment4Modified.Services;

namespace Assignment4Modified.ViewModels;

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

        AddCategoryCommand = new RelayCommand(AddCategory);
        AddProductCommand = new RelayCommand(AddProduct);
        IncreaseStockCommand = new RelayCommand(IncreaseStock, () => SelectedProduct != null);
        DeleteProductCommand = new RelayCommand(DeleteProduct, () => SelectedProduct != null);
        ClearSearchCommand = new RelayCommand(() => SearchText = "");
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

    private void AddCategory()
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

        // Insert in alphabetical order
        var category = new Category(name);
        int index = 0;
        while (index < Categories.Count && string.Compare(Categories[index].Name, name, StringComparison.CurrentCultureIgnoreCase) < 0)
            index++;
        Categories.Insert(index, category);

        if (!TrySave(store.SaveCategories, () => Categories.Remove(category)))
            return;

        NewCategoryName = "";
        NewProductCategory = category; // pre-select it in the Add Product form
        StatusMessage = $"Category \"{name}\" added.";
    }

    private void AddProduct()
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

        var product = new Product(store.NextProductId(), name, NewProductCategory!.Name, Math.Round(price, 2), quantity);
        store.Products.Add(product);

        if (!TrySave(store.SaveProducts, () => store.Products.Remove(product)))
            return;

        NewProductName = "";
        NewProductPrice = "";
        NewProductQuantity = "";
        SelectedProduct = product;
        StatusMessage = $"Product \"{product.Name}\" added with ID {product.Id}.";
    }

    private void IncreaseStock()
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

        product.Quantity += amount;

        if (!TrySave(store.SaveProducts, () => product.Quantity -= amount))
            return;

        StockToAdd = "";
        StatusMessage = $"Added {amount} to \"{product.Name}\". New stock: {product.Quantity}.";
    }

    private void DeleteProduct()
    {
        var product = SelectedProduct;
        if (product == null)
        {
            dialogs.ShowError("Select a product in the list first.");
            return;
        }

        if (!dialogs.Confirm($"Delete \"{product.Name}\"? Past sales keep their copy of it.", "Delete product"))
            return;

        int index = store.Products.IndexOf(product);
        store.Products.RemoveAt(index);

        if (!TrySave(store.SaveProducts, () => store.Products.Insert(index, product)))
            return;

        SelectedProduct = null;
        StatusMessage = $"Product \"{product.Name}\" deleted.";
    }

    // Runs a save; if it fails, undoes the in-memory change and shows the error,
    // so memory and disk never disagree
    private bool TrySave(Action save, Action undo)
    {
        try
        {
            save();
            return true;
        }
        catch (Exception ex)
        {
            undo();
            dialogs.ShowError("The change could not be saved and has been undone.\n\n" + ex.Message);
            return false;
        }
    }
}
