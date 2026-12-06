using System.Collections.ObjectModel;
using Assignment4Modified.Models;

namespace Assignment4Modified.Services;

// The single in-memory source of truth shared by all three tabs.
// A sale on the Sales tab immediately lowers stock on Product Management and appears in History.
public class DataStore
{
    private readonly IDataService dataService;

    public DataStore(IDataService dataService)
    {
        this.dataService = dataService;

        var categories = dataService.LoadCategories();
        var products = dataService.LoadProducts();
        var sales = dataService.LoadSales();

        // Add any category a product uses but that is missing from categories.csv
        bool addedMissing = false;
        foreach (var name in products.Select(p => p.Category).Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                categories.Add(new Category(name));
                addedMissing = true;
            }
        }

        Categories = new ObservableCollection<Category>(categories.OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase));
        Products = new ObservableCollection<Product>(products);
        Sales = new ObservableCollection<Sale>(sales);

        // Keep the two files consistent. Not critical, so a failed save here doesn't stop startup.
        if (addedMissing)
        {
            try { SaveCategories(); }
            catch { /* tried again the next time categories are saved */ }
        }
    }

    public ObservableCollection<Category> Categories { get; }
    public ObservableCollection<Product> Products { get; }
    public ObservableCollection<Sale> Sales { get; }

    // Highest existing ID + 1, or 1 when the list is empty
    public int NextProductId() => Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
    public int NextSaleId() => Sales.Count == 0 ? 1 : Sales.Max(s => s.Id) + 1;

    // Case-insensitive lookup, used to block duplicate categories
    public Category? FindCategory(string name) =>
        Categories.FirstOrDefault(c => c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

    public void SaveCategories() => dataService.SaveCategories(Categories);

    public void SaveProducts() => dataService.SaveProducts(Products);

    // Adds the sale and saves sales + products. If saving fails, the sale is removed
    // again and the error rethrown, so memory never holds a sale that isn't on disk.
    public void RecordSale(Sale sale)
    {
        Sales.Add(sale);
        try
        {
            dataService.SaveSales(Sales);
            dataService.SaveProducts(Products);
        }
        catch
        {
            Sales.Remove(sale);

            // The sales files may already have been written before products.csv failed,
            // so write them again without this sale
            try { dataService.SaveSales(Sales); }
            catch { /* the original error below is the one to report */ }

            throw;
        }
    }
}
