namespace PosSystem.Api.Entities
{
    public class SaleEntity
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public List<SaleItemEntity> Items { get; set; } = new();
    }
}
