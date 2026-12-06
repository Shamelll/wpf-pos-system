using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Input;
using Assignment4Modified.Common;
using Assignment4Modified.Models;
using Assignment4Modified.Services;

namespace Assignment4Modified.ViewModels;

// Sales tab: the product list on the left and the cart on the right
public class SalesViewModel : ObservableObject
{
    public const decimal TaxRate = 0.13m;

    private readonly DataStore store;
    private readonly IDialogService dialogs;

    private string searchText = "";
    private Product? selectedProduct;
    private string amountTendered = "";
    private string statusMessage = "";

    public SalesViewModel(DataStore store, IDialogService dialogs)
    {
        this.store = store;
        this.dialogs = dialogs;

        // Own filtered view, so searching here doesn't filter the Product Management grid
        // Grouped by category (one group of product tiles per category), sorted by name within each group
        var view = new ListCollectionView(store.Products) { Filter = MatchesSearch };
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(Product.Category)));
        view.SortDescriptions.Add(new SortDescription(nameof(Product.Category), ListSortDirection.Ascending));
        view.SortDescriptions.Add(new SortDescription(nameof(Product.Name), ListSortDirection.Ascending));
        Products = view;

        Cart.CollectionChanged += OnCartChanged;
        store.Products.CollectionChanged += OnProductsChanged;

        AddToCartCommand = new RelayCommand(p => AddToCart(p as Product), p => p is Product product && product.IsInStock);
        IncreaseQuantityCommand = new RelayCommand(p => { if (p is CartItem item) IncreaseQuantity(item); });
        DecreaseQuantityCommand = new RelayCommand(p => { if (p is CartItem item) DecreaseQuantity(item); });
        RemoveFromCartCommand = new RelayCommand(p => { if (p is CartItem item) Cart.Remove(item); });
        ClearCartCommand = new RelayCommand(ClearCart, () => Cart.Count > 0);
        CheckoutCommand = new RelayCommand(Checkout, () => Cart.Count > 0);
        ClearSearchCommand = new RelayCommand(() => SearchText = "");
    }

    // ---------- Product list ----------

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

    // Highlighted row, used by the double-click shortcut
    public Product? SelectedProduct
    {
        get => selectedProduct;
        set => SetProperty(ref selectedProduct, value);
    }

    private bool MatchesSearch(object obj)
    {
        if (obj is not Product p) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;

        string text = SearchText.Trim();
        return p.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)
            || p.Category.Contains(text, StringComparison.CurrentCultureIgnoreCase);
    }

    // ---------- Cart ----------

    public ObservableCollection<CartItem> Cart { get; } = new();

    public int ItemCount => Cart.Sum(i => i.Quantity);
    public decimal Subtotal => Cart.Sum(i => i.LineTotal);
    public decimal Tax => Math.Round(Subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
    public decimal Total => Subtotal + Tax;
    public string TaxLabel => $"Tax ({TaxRate * 100:0.##}%)";
    public bool IsCartEmpty => Cart.Count == 0;

    // Optional cash amount typed by the cashier
    public string AmountTendered
    {
        get => amountTendered;
        set
        {
            if (SetProperty(ref amountTendered, value ?? ""))
                OnPropertyChanged(nameof(Change));
        }
    }

    // AmountTendered: Total, or null when the amount is blank, invalid or too low
    public decimal? Change =>
        TryParseAmount(AmountTendered, out decimal amount) && amount >= Total && Cart.Count > 0
            ? amount - Total
            : null;

    // Green confirmation line under the checkout button
    public string StatusMessage
    {
        get => statusMessage;
        private set => SetProperty(ref statusMessage, value);
    }

    // ---------- Commands ----------

    public ICommand AddToCartCommand { get; }
    public ICommand IncreaseQuantityCommand { get; }
    public ICommand DecreaseQuantityCommand { get; }
    public ICommand RemoveFromCartCommand { get; }
    public ICommand ClearCartCommand { get; }
    public ICommand CheckoutCommand { get; }
    public ICommand ClearSearchCommand { get; }

    public void AddToCart(Product? product)
    {
        product ??= SelectedProduct;
        if (product == null || !product.IsInStock) return;

        var line = Cart.FirstOrDefault(i => i.Product == product);
        int inCart = line?.Quantity ?? 0;

        if (inCart >= product.Quantity)
        {
            dialogs.ShowInfo($"Only {product.Quantity} of \"{product.Name}\" in stock, and they are all in the cart already.", "Not enough stock");
            return;
        }

        if (line != null)
            line.Quantity++;
        else
            Cart.Add(new CartItem(product));

        StatusMessage = "";
    }

    public void IncreaseQuantity(CartItem item)
    {
        if (item.Quantity >= item.Product.Quantity)
        {
            dialogs.ShowInfo($"Only {item.Product.Quantity} of \"{item.Product.Name}\" in stock.", "Not enough stock");
            return;
        }

        item.Quantity++;
    }

    public void DecreaseQuantity(CartItem item)
    {
        if (item.Quantity <= 1)
            Cart.Remove(item);
        else
            item.Quantity--;
    }

    private void ClearCart()
    {
        if (Cart.Count == 0) return;
        if (!dialogs.Confirm("Remove all items from the cart?", "Clear cart")) return;

        Cart.Clear();
        StatusMessage = "";
    }

    public void Checkout()
    {
        if (Cart.Count == 0) return;

        decimal total = Total;

        // 1. Amount tendered, if typed, must be a valid number and at least the total
        decimal? tendered = null;
        if (!string.IsNullOrWhiteSpace(AmountTendered))
        {
            if (!TryParseAmount(AmountTendered, out decimal amount))
            {
                dialogs.ShowError("The amount tendered is not a valid number.");
                return;
            }
            if (amount < total)
            {
                dialogs.ShowError($"The amount tendered ({Money(amount)}) is less than the total ({Money(total)}).");
                return;
            }
            tendered = amount;
        }

        // 2. Re-check stock, in case it changed since the items were added
        var shortLines = Cart.Where(i => i.Quantity > i.Product.Quantity).ToList();
        if (shortLines.Count > 0)
        {
            dialogs.ShowError("Not enough stock for:\n" + string.Join("\n",
                shortLines.Select(i => $"• {i.Product.Name} (in cart: {i.Quantity}, in stock: {i.Product.Quantity})")));
            return;
        }

        // 3. Confirm
        if (!dialogs.Confirm($"Complete the sale of {ItemCount} item(s) for {Money(total)}?", "Finalize purchase"))
            return;

        // 4. Build the sale with a snapshot of each line
        int saleId = store.NextSaleId();
        var items = Cart.Select(i => new SaleItem(saleId, i.Product.Id, i.Product.Name, i.Product.Category, i.Product.Price, i.Quantity)).ToList();
        var sale = new Sale(saleId, DateTime.Now, items, Subtotal, Tax, total);

        // 5. Lower stock
        foreach (var line in Cart)
            line.Product.Quantity -= line.Quantity;

        // 6. Save; on failure put the stock back
        try
        {
            store.RecordSale(sale);
        }
        catch (Exception ex)
        {
            foreach (var line in Cart)
                line.Product.Quantity += line.Quantity;

            dialogs.ShowError("The sale could not be saved, so it was cancelled.\n\n" + ex.Message);
            return;
        }

        // 7. Done
        Cart.Clear();
        AmountTendered = "";
        StatusMessage = tendered.HasValue
            ? $"Sale #{saleId} completed. Total {Money(total)}, change {Money(tendered.Value - total)}."
            : $"Sale #{saleId} completed. Total {Money(total)}.";
    }

    // ---------- Keeping totals live ----------

    private void OnCartChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems != null)
            foreach (CartItem item in e.OldItems) item.PropertyChanged -= OnCartItemChanged;
        if (e.NewItems != null)
            foreach (CartItem item in e.NewItems) item.PropertyChanged += OnCartItemChanged;

        RaiseTotalsChanged();
        OnPropertyChanged(nameof(IsCartEmpty));
    }

    private void OnCartItemChanged(object? sender, PropertyChangedEventArgs e) => RaiseTotalsChanged();

    private void RaiseTotalsChanged()
    {
        OnPropertyChanged(nameof(ItemCount));
        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(Tax));
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(Change));
    }

    // A product deleted on the Product Management tab is removed from the cart too
    private void OnProductsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        foreach (var line in Cart.Where(i => !store.Products.Contains(i.Product)).ToList())
            Cart.Remove(line);
    }

    // ---------- Helpers ----------

    // Typed amounts are parsed in the user's culture
    private static bool TryParseAmount(string text, out decimal amount) =>
        decimal.TryParse(text.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out amount);

    private static string Money(decimal value) => value.ToString("C", CultureInfo.CurrentCulture);
}
