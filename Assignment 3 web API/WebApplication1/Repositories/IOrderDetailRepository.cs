using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public interface IOrderDetailRepository
    {
        IQueryable<OrderDetail> Query();
        Task<OrderDetail?> GetByKeyAsync(int orderId, int productId);
        Task<bool> ExistsAsync(int orderId, int productId);
        Task<bool> ProductExistsAsync(int productId);
        Task<OrderDetail> CreateAsync(OrderDetail detail);
        Task<bool> UpdateAsync(OrderDetail detail);
        Task<bool> DeleteAsync(int orderId, int productId);
    }
}
