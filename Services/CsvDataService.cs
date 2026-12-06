using System.Globalization;
using System.IO;
using Assignment4Modified.Models;

namespace Assignment4Modified.Services;

/*
 * Stores everything in four CSV files in one folder:
 *   categories.csv  Name
 *   products.csv    Id, Name, Category, Price, Quantity
 *   sales.csv       SaleId, Date, Subtotal, Tax, Total
 *   sale_items.csv  SaleId, ProductId, ProductName, Category, UnitPrice, Quantity
 * Numbers and dates are always written in the invariant culture, so the files read
 * the same on any PC whatever its regional settings.
 */
public class CsvDataService : IDataService
{
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static readonly string[] CategoryHeader = { "Name" };
    private static readonly string[] ProductHeader = { "Id", "Name", "Category", "Price", "Quantity" };
    private static readonly string[] SaleHeader = { "SaleId", "Date", "Subtotal", "Tax", "Total" };
    private static readonly string[] SaleItemHeader = { "SaleId", "ProductId", "ProductName", "Category", "UnitPrice", "Quantity" };

    private readonly string categoriesPath;
    private readonly string productsPath;
    private readonly string salesPath;
    private readonly string saleItemsPath;

    public CsvDataService(string dataFolder)
    {
        Directory.CreateDirectory(dataFolder);

        categoriesPath = Path.Combine(dataFolder, "categories.csv");
        productsPath = Path.Combine(dataFolder, "products.csv");
        salesPath = Path.Combine(dataFolder, "sales.csv");
        saleItemsPath = Path.Combine(dataFolder, "sale_items.csv");

        EnsureSeedData();
    }

    // ---------- Loading (unreadable rows are skipped) ----------

    public List<Category> LoadCategories()
    {
        return CsvUtil.ReadRows(categoriesPath)
            .Where(r => r.Length >= 1 && r[0].Trim().Length > 0)
            .Select(r => new Category(r[0].Trim()))
            .ToList();
    }

    public List<Product> LoadProducts()
    {
        var products = new List<Product>();

        foreach (var r in CsvUtil.ReadRows(productsPath))
        {
            if (r.Length < 5) continue;

            if (!int.TryParse(r[0], NumberStyles.Integer, Inv, out int id) ||
                !decimal.TryParse(r[3], NumberStyles.Number, Inv, out decimal price) ||
                !int.TryParse(r[4], NumberStyles.Integer, Inv, out int quantity))
                continue;

            products.Add(new Product(id, r[1].Trim(), r[2].Trim(), price, quantity));
        }

        return products;
    }

    // Reads sale_items.csv first, groups the lines by sale ID, then attaches them to each sale
    public List<Sale> LoadSales()
    {
        var itemsBySale = new Dictionary<int, List<SaleItem>>();

        foreach (var r in CsvUtil.ReadRows(saleItemsPath))
        {
            if (r.Length < 6) continue;

            if (!int.TryParse(r[0], NumberStyles.Integer, Inv, out int saleId) ||
                !int.TryParse(r[1], NumberStyles.Integer, Inv, out int productId) ||
                !decimal.TryParse(r[4], NumberStyles.Number, Inv, out decimal unitPrice) ||
                !int.TryParse(r[5], NumberStyles.Integer, Inv, out int quantity))
                continue;

            if (!itemsBySale.TryGetValue(saleId, out var list))
                itemsBySale[saleId] = list = new List<SaleItem>();

            list.Add(new SaleItem(saleId, productId, r[2], r[3], unitPrice, quantity));
        }

        var sales = new List<Sale>();

        foreach (var r in CsvUtil.ReadRows(salesPath))
        {
            if (r.Length < 5) continue;

            if (!int.TryParse(r[0], NumberStyles.Integer, Inv, out int id) ||
                !DateTime.TryParseExact(r[1], DateFormat, Inv, DateTimeStyles.None, out DateTime date) ||
                !decimal.TryParse(r[2], NumberStyles.Number, Inv, out decimal subtotal) ||
                !decimal.TryParse(r[3], NumberStyles.Number, Inv, out decimal tax) ||
                !decimal.TryParse(r[4], NumberStyles.Number, Inv, out decimal total))
                continue;

            var items = itemsBySale.TryGetValue(id, out var lines) ? lines : new List<SaleItem>();
            sales.Add(new Sale(id, date, items, subtotal, tax, total));
        }

        return sales;
    }

    // Saving

    public void SaveCategories(IEnumerable<Category> categories)
    {
        CsvUtil.WriteRows(categoriesPath, CategoryHeader, categories.Select(c => new[] { c.Name }));
    }

    public void SaveProducts(IEnumerable<Product> products)
    {
        CsvUtil.WriteRows(productsPath, ProductHeader, products.Select(p => new[]
        {
            p.Id.ToString(Inv), p.Name, p.Category, p.Price.ToString(Inv), p.Quantity.ToString(Inv)
        }));
    }

    // Writes both sales.csv and sale_items.csv
    public void SaveSales(IEnumerable<Sale> sales)
    {
        var list = sales.ToList();

        CsvUtil.WriteRows(salesPath, SaleHeader, list.Select(s => new[]
        {
            s.Id.ToString(Inv), s.Date.ToString(DateFormat, Inv),
            s.Subtotal.ToString(Inv), s.Tax.ToString(Inv), s.Total.ToString(Inv)
        }));

        CsvUtil.WriteRows(saleItemsPath, SaleItemHeader, list.SelectMany(s => s.Items).Select(i => new[]
        {
            i.SaleId.ToString(Inv), i.ProductId.ToString(Inv), i.ProductName, i.Category,
            i.UnitPrice.ToString(Inv), i.Quantity.ToString(Inv)
        }));
    }


    // Writes sample categories and products only when neither file exists, and an empty
    // sales.csv if there isn't one. Existing data is never overwritten.
    private void EnsureSeedData()
    {
        if (!File.Exists(categoriesPath) && !File.Exists(productsPath))
        {
            SaveCategories(new[] { "Bakery", "Beverages", "Dairy", "Household", "Snacks" }.Select(n => new Category(n)));

            SaveProducts(new[]
            {
                new Product(1, "Cola 355ml", "Beverages", 1.49m, 48),
                new Product(2, "Orange Juice 1L", "Beverages", 3.29m, 20),
                new Product(3, "Bottled Water 500ml", "Beverages", 0.99m, 60),
                new Product(4, "Potato Chips", "Snacks", 2.49m, 30),
                new Product(5, "Chocolate Bar", "Snacks", 1.79m, 40),
                new Product(6, "Salted Peanuts", "Snacks", 2.19m, 0),
                new Product(7, "White Bread", "Bakery", 2.99m, 15),
                new Product(8, "Croissant", "Bakery", 1.59m, 12),
                new Product(9, "Milk 1L", "Dairy", 1.89m, 25),
                new Product(10, "Cheddar Cheese 200g", "Dairy", 4.49m, 10),
                new Product(11, "Paper Towels", "Household", 3.99m, 18),
                new Product(12, "Dish Soap 500ml", "Household", 2.79m, 14)
            });
        }

        if (!File.Exists(salesPath))
            CsvUtil.WriteRows(salesPath, SaleHeader, Enumerable.Empty<string[]>());
    }
}
