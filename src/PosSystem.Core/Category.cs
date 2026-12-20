namespace PosSystem.Core;

// A product category, e.g. "Beverages" Products refer to it by name.
public class Category
{
    public Category(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public string Name { get; }
    public int Id { get; }

    // Lets a category display correctly even where no display path is set
    public override string ToString() => Name;
}
