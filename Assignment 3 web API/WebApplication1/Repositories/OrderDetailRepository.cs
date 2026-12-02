using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public class OrderDetailRepository : IOrderDetailRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderDetailRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IQueryable<OrderDetail> Query()
            => _dbContext.OrderDetails.AsNoTracking();

        public async Task<OrderDetail?> GetByKeyAsync(int orderId, int productId)
            => await _dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == productId);

        public async Task<bool> ExistsAsync(int orderId, int productId)
            => await _dbContext.OrderDetails
                .AnyAsync(od => od.OrderId == orderId && od.ProductId == productId);

        public async Task<bool> ProductExistsAsync(int productId)
            => await _dbContext.Products.AnyAsync(p => p.Id == productId);

        public async Task<OrderDetail> CreateAsync(OrderDetail detail)
        {
            await _dbContext.OrderDetails.AddAsync(detail);
            await _dbContext.SaveChangesAsync();
            return detail;
        }

        public async Task<bool> UpdateAsync(OrderDetail detail)
        {
            _dbContext.OrderDetails.Update(detail);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int orderId, int productId)
        {
            var detail = await GetByKeyAsync(orderId, productId);
            if (detail is null)
                return false;

            _dbContext.OrderDetails.Remove(detail);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
