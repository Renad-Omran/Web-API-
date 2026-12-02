using WebApplication1.Dtos.OrderDetailDtos;
using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public interface IOrderDetailService
    {
        Task<GenericResult<PaginatedList<GetOrderDetailResponse>>> GetAllAsync(int pageNumber, int pageSize, int? orderId, int? productId);
        Task<GenericResult<GetOrderDetailResponse>> GetByKeyAsync(int orderId, int productId);
        Task<GenericResult<GetOrderDetailResponse>> CreateAsync(CreateOrderDetailRequest request);
        Task<Result> UpdateAsync(int orderId, int productId, UpdateOrderDetailRequest request);
        Task<Result> DeleteAsync(int orderId, int productId);
    }
}
