using Assignment4Modified.Models;

namespace Assignment4Modified.Services;


public interface IDataService
{
    List<Category> LoadCategories();
    List<Product> LoadProducts();
    List<Sale> LoadSales();

    void SaveCategories(IEnumerable<Category> categories);
    void SaveProducts(IEnumerable<Product> products);
    void SaveSales(IEnumerable<Sale> sales);
}
