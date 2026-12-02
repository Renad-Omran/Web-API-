namespace WebApplication1.Entities
{
    // Not inheriting BaseEntity because its key is composite (OrderId + ProductId).
    public class OrderDetail
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public virtual Order Order { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}
