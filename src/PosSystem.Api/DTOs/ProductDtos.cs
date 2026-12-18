namespace PosSystem.Api.DTOs
{
    // OUT: a product as the API returns it, with the category's name instead of its id
    public record ProductDto(int Id, string Name, string Category, decimal Price, int Quantity);

    // IN: POST /api/products
    public record CreateProductRequest(string Name, decimal Price, int Quantity, int CategoryId);

    // IN: PUT /api/products/{id}
    // No Quantity here: stock only changes through AddStockRequest or a sale
    public record UpdateProductRequest(string Name, decimal Price, int CategoryId);

    // IN: POST /api/products/{id}/stock
    public record AddStockRequest(int Amount);
}
