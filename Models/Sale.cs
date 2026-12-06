namespace Assignment4Modified.Models;

// One completed purchase
public class Sale
{
    public Sale(int id, DateTime date, IEnumerable<SaleItem> items, decimal subtotal, decimal tax, decimal total)
    {
        Id = id;
        Date = date;
        Items = items.ToList();
        Subtotal = subtotal;
        Tax = tax;
        Total = total;
    }

    // Sale number, assigned as the highest existing ID + 1
    public int Id { get; }

    // Local date and time of checkout
    public DateTime Date { get; }

    public List<SaleItem> Items { get; }

    public decimal Subtotal { get; }
    public decimal Tax { get; }
    public decimal Total { get; }

    // Total number of units across all lines
    public int ItemCount => Items.Sum(i => i.Quantity);
}

// One line of a completed sale. A snapshot: renaming, repricing or deleting
// the product later does not change past sales.
public class SaleItem
{
    public SaleItem(int saleId, int productId, string productName, string category, decimal unitPrice, int quantity)
    {
        SaleId = saleId;
        ProductId = productId;
        ProductName = productName;
        Category = category;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public int SaleId { get; }
    public int ProductId { get; }
    public string ProductName { get; }
    public string Category { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; }

    public decimal LineTotal => UnitPrice * Quantity;
}
