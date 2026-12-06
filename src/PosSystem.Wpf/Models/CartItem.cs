using Assignment4Modified.Common;

namespace Assignment4Modified.Models;

// One line in the shopping cart 
public class CartItem : ObservableObject
{
    private int quantity;

    public CartItem(Product product, int quantity = 1)
    {
        Product = product;
        this.quantity = quantity;
    }

    // The real product so price and stock checks always use current values
    public Product Product { get; }

    // Units the customer is buying
    public int Quantity
    {
        get => quantity;
        set
        {
            if (SetProperty(ref quantity, value))
                OnPropertyChanged(nameof(LineTotal));
        }
    }

    public decimal LineTotal => Product.Price * Quantity;
}
