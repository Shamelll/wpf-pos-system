namespace Assignment4Modified.Models;

// A product category, e.g. "Beverages" Products refer to it by name.
public class Category
{
    public Category(string name)
    {
        Name = name;
    }

    public string Name { get; }

    // Lets a category display correctly even where no display path is set
    public override string ToString() => Name;
}
