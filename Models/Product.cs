using Assignment4Modified.Common;

namespace Assignment4Modified.Models;

// One item for sale. Every property raises a change notification,
// so a stock change on one tab updates the other tabs straight away.
public class Product : ObservableObject
{
    private int id;
    private string name;
    private string category;
    private decimal price;
    private int quantity;

    public Product(int id, string name, string category, decimal price, int quantity)
    {
        this.id = id;
        this.name = name;
        this.category = category;
        this.price = price;
        this.quantity = quantity;
    }

    // Unique number, assigned as the highest existing ID + 1
    public int Id
    {
        get => id;
        set => SetProperty(ref id, value);
    }

    // Display name, unique (case-insensitive)
    public string Name
    {
        get => name;
        set => SetProperty(ref name, value);
    }

    // Name of the product's category
    public string Category
    {
        get => category;
        set => SetProperty(ref category, value);
    }

    // Unit price
    public decimal Price
    {
        get => price;
        set => SetProperty(ref price, value);
    }

    // Units currently in stock
    public int Quantity
    {
        get => quantity;
        set
        {
            if (SetProperty(ref quantity, value))
                OnPropertyChanged(nameof(IsInStock));
        }
    }

    public bool IsInStock => Quantity > 0;
}
