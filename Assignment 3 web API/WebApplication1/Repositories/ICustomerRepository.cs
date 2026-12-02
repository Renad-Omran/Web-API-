using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public interface ICustomerRepository : IGenericRepositroy<Customer>
    {
        Task<bool> ExistsAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);
    }
}
