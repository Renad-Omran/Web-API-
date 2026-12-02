using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public interface IOrderService
    {
        Task<GenericResult<PaginatedList<GetOrderResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, int? customerId, DateTime? fromDate, DateTime? toDate);
        Task<GenericResult<GetOrderResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetOrderResponse>> CreateAsync(CreateOrderRequest request);
        Task<Result> UpdateAsync(int id, UpdateOrderRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
