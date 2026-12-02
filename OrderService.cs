using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Entities;
using WebApplication1.Helper;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public class OrderService(ApplicationDbContext dbContext, IMapper mapper, ILogger<OrderService> logger) : IOrderService
    {
        public async Task<GenericResult<PaginatedList<GetOrderResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, int? customerId, DateTime? fromDate, DateTime? toDate)
        {
            var query = dbContext.Orders.AsNoTracking();

            if (customerId.HasValue)
                query = query.Where(o => o.CustomerId == customerId.Value);

            if (fromDate.HasValue)
                query = query.Where(o => o.OrderDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(o => o.OrderDate <= toDate.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(o => o.Customer.Name.Contains(searchTerm));

            var page = await query
                .OrderByDescending(o => o.OrderDate)
                .ProjectTo<GetOrderResponse>(mapper.ConfigurationProvider)
                .ToPaginatedListAsync(pageNumber, pageSize);

            logger.LogInformation("Fetched orders page {Page}, total records: {Total}.", pageNumber, page.TotalRecords);
            return GenericResult<PaginatedList<GetOrderResponse>>.Success(page);
        }

        public async Task<GenericResult<GetOrderResponse>> GetByIdAsync(int id)
        {
            var order = await dbContext.Orders
                .AsNoTracking()
                .Where(o => o.Id == id)
                .ProjectTo<GetOrderResponse>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (order is null)
            {
                logger.LogWarning("Order with ID = {Id} is not found.", id);
                return GenericResult<GetOrderResponse>.Failure($"Order with ID = {id} is not found.");
            }

            return GenericResult<GetOrderResponse>.Success(order);
        }

        public async Task<GenericResult<GetOrderResponse>> CreateAsync(CreateOrderRequest request)
        {
            var customerExists = await dbContext.Customers.AnyAsync(c => c.Id == request.CustomerId);
            if (!customerExists)
            {
                logger.LogWarning("Cannot create order: customer with ID = {Id} is not found.", request.CustomerId);
                return GenericResult<GetOrderResponse>.Failure($"Customer with ID = {request.CustomerId} is not found.");
            }

            var order = new Order { CustomerId = request.CustomerId, OrderDate = request.OrderDate };

            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Order created with ID = {Id}.", order.Id);
            return await GetByIdAsync(order.Id);
        }

        public async Task<Result> UpdateAsync(int id, UpdateOrderRequest request)
        {
            var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order is null)
            {
                logger.LogWarning("Order with ID = {Id} is not found for update.", id);
                return Result.Failure($"Order with ID = {id} is not found.");
            }

            var customerExists = await dbContext.Customers.AnyAsync(c => c.Id == request.CustomerId);
            if (!customerExists)
            {
                logger.LogWarning("Cannot update order: customer with ID = {Id} is not found.", request.CustomerId);
                return Result.Failure($"Customer with ID = {request.CustomerId} is not found.");
            }

            order.CustomerId = request.CustomerId;
            order.OrderDate = request.OrderDate;
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Order with ID = {Id} updated.", id);
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order is null)
            {
                logger.LogWarning("Order with ID = {Id} is not found for delete.", id);
                return Result.Failure($"Order with ID = {id} is not found.");
            }

            dbContext.Orders.Remove(order); // soft delete via interceptor
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Order with ID = {Id} deleted (soft).", id);
            return Result.Success();
        }
    }
}
