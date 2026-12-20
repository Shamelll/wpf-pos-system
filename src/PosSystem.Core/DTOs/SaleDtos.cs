namespace PosSystem.Core.DTOs
{
    // OUT: one line on a receipt. A snapshot of the product at the time of the sale.
    public record SaleItemDto(int ProductId, string ProductName, string Category, decimal UnitPrice, int Quantity, decimal LineTotal);

    // OUT: a completed sale with all its lines
    public record SaleDto(int Id, DateTime Date, List<SaleItemDto> Items, decimal SubTotal, decimal Tax, decimal Total);

    // IN: one line of the cart at checkout. Only the product and how many:
    // the server looks up the price itself, so the client can't choose its own prices.
    public record CreateSaleItemRequest(int ProductId, int Quantity);

    // IN: POST /api/sales (checkout)
    public record CreateSaleRequest(List<CreateSaleItemRequest> Items);
}
