namespace WebApplication1.Dtos.OrderDtos
{
    public record CreateOrderRequest(int CustomerId, DateTime OrderDate);
    public record UpdateOrderRequest(int CustomerId, DateTime OrderDate);

    public class GetOrderResponse
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public List<GetOrderDetailResponse> Items { get; set; } = new();
    }

    public class GetOrderDetailResponse
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
