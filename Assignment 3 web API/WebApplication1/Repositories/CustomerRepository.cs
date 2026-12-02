using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> ExistsAsync(int id)
            => await _dbContext.Customers.AnyAsync(c => c.Id == id);

        public async Task<Customer?> GetByEmailAsync(string email)
            => await _dbContext.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Email == email);
    }
}
