using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public interface IGenericRepositroy<T> where T : BaseEntity
    {
        IQueryable<T> Query();
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> CreateAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
    }
}
