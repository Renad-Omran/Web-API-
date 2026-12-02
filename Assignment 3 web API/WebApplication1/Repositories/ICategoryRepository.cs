using WebApplication1.Entities;
using WebApplication1.Results;

namespace WebApplication1.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<PaginatedList<Category>> GetAllAsync(int pageNumber, int PageSize, string? searchTerm);
        Task<Category?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category category);
        Task<bool> UpdateAsync(Category category);
        Task<bool> DeleteAsync(int id);
    }
}
