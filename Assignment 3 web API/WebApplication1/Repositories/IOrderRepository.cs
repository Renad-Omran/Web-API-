using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public interface IOrderRepository : IGenericRepositroy<Order>
    {
        Task<bool> ExistsAsync(int id);
        Task<Order?> GetOrderWithDetailsAsync(int id);
    }
}
