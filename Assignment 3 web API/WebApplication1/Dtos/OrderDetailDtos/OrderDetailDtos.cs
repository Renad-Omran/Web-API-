namespace WebApplication1.Dtos.OrderDetailDtos
{
    public record CreateOrderDetailRequest(int OrderId, int ProductId, int Quantity);
    public record UpdateOrderDetailRequest(int Quantity);
}
