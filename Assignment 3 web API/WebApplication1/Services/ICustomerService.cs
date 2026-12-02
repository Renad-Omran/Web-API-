using WebApplication1.Dtos.CustomerDtos;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public interface ICustomerService
    {
        Task<GenericResult<PaginatedList<GetCustomerResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetCustomerResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetCustomerResponse>> CreateAsync(CreateCustomerRequest request);
        Task<Result> UpdateAsync(int id, UpdateCustomerRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
