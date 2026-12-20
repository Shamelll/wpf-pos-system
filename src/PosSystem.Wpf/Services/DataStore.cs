using PosSystem.Core;
using PosSystem.Core.DTOs;
using PosSystem.Wpf.Models;
using System.Collections.ObjectModel;

namespace PosSystem.Wpf.Services;

// The single in-memory source of truth shared by all three tabs.
// A sale on the Sales tab immediately lowers stock on Product Management and appears in History.
public class DataStore
{
    private readonly PosApiClient api;
    public DataStore(PosApiClient api)
    {
        this.api = api;
    }

    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Sale> Sales { get; } = new();

    // Called once at startup: fills the collections from the API
    public async Task LoadAsync()
    {
        var categories = await api.GetCategoriesAsync();
        var products = await api.GetProductsAsync();
        var sales = await api.GetSalesAsync();

        Categories.Clear();
        foreach (var dto in categories)
            Categories.Add(ToCategory(dto));

        Products.Clear();
        foreach (var dto in products)
            Products.Add(ToProduct(dto));

        Sales.Clear();
        foreach (var dto in sales)
            Sales.Add(ToSale(dto));
    }

    // Case insensitive lookup used to block duplicate categories before asking the API
    public Category? FindCategory(string name) =>
        Categories.FirstOrDefault(c => c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

    // ---------- Categories ----------
    public async Task<Category> AddCategoryAsync(string name)
    {
        var dto = await api.CreateCategoryAsync(name);
        var category = ToCategory(dto);

        // Insert in alphabetical order, so the list stays sorted
        int index = 0;
        while (index < Categories.Count &&
               string.Compare(Categories[index].Name, category.Name, StringComparison.CurrentCultureIgnoreCase) < 0)
            index++;
        Categories.Insert(index, category);

        return category;
    }

    // ---------- Products ----------

    public async Task<Product> AddProductAsync(string name, Category category, decimal price, int quantity)
    {
        var request = new CreateProductRequest(name, price, quantity, category.Id);
        var dto = await api.CreateProductAsync(request);

        var product = ToProduct(dto);     // has the id the database gave it
        Products.Add(product);
        return product;
    }

    // Name, category and price can be edited. Stock is only changed
    // through IncreaseStockAsync or a sale.
    public async Task UpdateProductAsync(Product product, string name, Category category, decimal price)
    {
        var dto = await api.UpdateProductAsync(product.Id, new UpdateProductRequest(name, price, category.Id));

        // Change the existing object so the UI updates
        product.Name = dto.Name;
        product.Category = dto.Category;
        product.Price = dto.Price;
    }

    public async Task IncreaseStockAsync(Product product, int amount)
    {
        var dto = await api.AddStockAsync(product.Id, amount);
        product.Quantity = dto.Quantity;  // Product raises PropertyChanged, so every tab updates
    }

    public async Task DeleteProductAsync(Product product)
    {
        await api.DeleteProductAsync(product.Id);
        Products.Remove(product);
    }

    // ---------- Sales ----------
    // Sends only product ids and quantities letting the API works out prices, tax and totals
    public async Task<Sale> CheckoutAsync(IEnumerable<CartItem> cart)
    {
        var lines = cart.ToList();
        var request = new CreateSaleRequest(
            lines.Select(l => new CreateSaleItemRequest(l.Product.Id, l.Quantity)).ToList());

        var dto = await api.CheckoutAsync(request);

        // The API lowered the stock in the database, do the same in memory
        foreach (var line in lines)
            line.Product.Quantity -= line.Quantity;

        var sale = ToSale(dto);
        Sales.Add(sale);
        return sale;
    }

    // ---------- DTO -> WPF model ----------
    private static Category ToCategory(CategoryDto dto) => new(dto.Id, dto.Name);

    private static Product ToProduct(ProductDto dto) =>
        new(dto.Id, dto.Name, dto.Category, dto.Price, dto.Quantity);

    private static Sale ToSale(SaleDto dto) =>
        new(dto.Id,
            dto.Date,
            dto.Items.Select(i => new SaleItem(dto.Id, i.ProductId, i.ProductName, i.Category, i.UnitPrice, i.Quantity)),
            dto.SubTotal,
            dto.Tax,
            dto.Total);

}
