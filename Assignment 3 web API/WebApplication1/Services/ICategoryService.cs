using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<GenericResult<GetCategoryReponse>?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category entity);
        Task<bool> UpdateAsync(Category entity);
        Task<bool> DeleteAsync(int id);
    }
}
