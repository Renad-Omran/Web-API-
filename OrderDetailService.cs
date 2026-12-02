using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.OrderDetailDtos;
using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Entities;
using WebApplication1.Helper;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public class OrderDetailService(ApplicationDbContext dbContext, IMapper mapper, ILogger<OrderDetailService> logger) : IOrderDetailService
    {
        public async Task<GenericResult<PaginatedList<GetOrderDetailResponse>>> GetAllAsync(int pageNumber, int pageSize, int? orderId, int? productId)
        {
            var query = dbContext.OrderDetails.AsNoTracking();

            if (orderId.HasValue)
                query = query.Where(od => od.OrderId == orderId.Value);

            if (productId.HasValue)
                query = query.Where(od => od.ProductId == productId.Value);

            var page = await query
                .OrderBy(od => od.OrderId)
                .ThenBy(od => od.ProductId)
                .ProjectTo<GetOrderDetailResponse>(mapper.ConfigurationProvider)
                .ToPaginatedListAsync(pageNumber, pageSize);

            logger.LogInformation("Fetched order details page {Page}, total records: {Total}.", pageNumber, page.TotalRecords);
            return GenericResult<PaginatedList<GetOrderDetailResponse>>.Success(page);
        }

        public async Task<GenericResult<GetOrderDetailResponse>> GetByKeyAsync(int orderId, int productId)
        {
            var detail = await dbContext.OrderDetails
                .AsNoTracking()
                .Where(od => od.OrderId == orderId && od.ProductId == productId)
                .ProjectTo<GetOrderDetailResponse>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (detail is null)
            {
                logger.LogWarning("OrderDetail with OrderId = {OrderId} and ProductId = {ProductId} is not found.", orderId, productId);
                return GenericResult<GetOrderDetailResponse>.Failure($"OrderDetail with OrderId = {orderId} and ProductId = {productId} is not found.");
            }

            return GenericResult<GetOrderDetailResponse>.Success(detail);
        }

        public async Task<GenericResult<GetOrderDetailResponse>> CreateAsync(CreateOrderDetailRequest request)
        {
            if (request.Quantity <= 0)
                return GenericResult<GetOrderDetailResponse>.Failure("Quantity must be greater than zero.");

            var orderExists = await dbContext.Orders.AnyAsync(o => o.Id == request.OrderId);
            if (!orderExists)
                return GenericResult<GetOrderDetailResponse>.Failure($"Order with ID = {request.OrderId} is not found.");

            var productExists = await dbContext.Products.AnyAsync(p => p.Id == request.ProductId);
            if (!productExists)
                return GenericResult<GetOrderDetailResponse>.Failure($"Product with ID = {request.ProductId} is not found.");

            var alreadyExists = await dbContext.OrderDetails
                .AnyAsync(od => od.OrderId == request.OrderId && od.ProductId == request.ProductId);
            if (alreadyExists)
                return GenericResult<GetOrderDetailResponse>.Failure("This product is already in the order. Use PUT to change its quantity.");

            dbContext.OrderDetails.Add(new OrderDetail
            {
                OrderId = request.OrderId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
            await dbContext.SaveChangesAsync();

            logger.LogInformation("OrderDetail added: OrderId = {OrderId}, ProductId = {ProductId}.", request.OrderId, request.ProductId);
            return await GetByKeyAsync(request.OrderId, request.ProductId);
        }

        public async Task<Result> UpdateAsync(int orderId, int productId, UpdateOrderDetailRequest request)
        {
            if (request.Quantity <= 0)
                return Result.Failure("Quantity must be greater than zero.");

            var detail = await dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == productId);

            if (detail is null)
            {
                logger.LogWarning("OrderDetail with OrderId = {OrderId} and ProductId = {ProductId} is not found for update.", orderId, productId);
                return Result.Failure($"OrderDetail with OrderId = {orderId} and ProductId = {productId} is not found.");
            }

            detail.Quantity = request.Quantity;
            await dbContext.SaveChangesAsync();

            logger.LogInformation("OrderDetail OrderId = {OrderId}, ProductId = {ProductId} updated.", orderId, productId);
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int orderId, int productId)
        {
            var detail = await dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == productId);

            if (detail is null)
            {
                logger.LogWarning("OrderDetail with OrderId = {OrderId} and ProductId = {ProductId} is not found for delete.", orderId, productId);
                return Result.Failure($"OrderDetail with OrderId = {orderId} and ProductId = {productId} is not found.");
            }

            dbContext.OrderDetails.Remove(detail); // hard delete: OrderDetail isn't a BaseEntity
            await dbContext.SaveChangesAsync();

            logger.LogInformation("OrderDetail OrderId = {OrderId}, ProductId = {ProductId} deleted.", orderId, productId);
            return Result.Success();
        }
    }
}
