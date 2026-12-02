using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.CustomerDtos;
using WebApplication1.Entities;
using WebApplication1.Helper;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public class CustomerService(ApplicationDbContext dbContext, IMapper mapper, ILogger<CustomerService> logger) : ICustomerService
    {
        public async Task<GenericResult<PaginatedList<GetCustomerResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = dbContext.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(c => c.Name.Contains(searchTerm) || c.Email.Contains(searchTerm));

            var page = await query
                .OrderBy(c => c.Id)
                .ProjectTo<GetCustomerResponse>(mapper.ConfigurationProvider)
                .ToPaginatedListAsync(pageNumber, pageSize);

            logger.LogInformation("Fetched customers page {Page}, total records: {Total}.", pageNumber, page.TotalRecords);
            return GenericResult<PaginatedList<GetCustomerResponse>>.Success(page);
        }

        public async Task<GenericResult<GetCustomerResponse>> GetByIdAsync(int id)
        {
            var customer = await dbContext.Customers
                .AsNoTracking()
                .Where(c => c.Id == id)
                .ProjectTo<GetCustomerResponse>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (customer is null)
            {
                logger.LogWarning("Customer with ID = {Id} is not found.", id);
                return GenericResult<GetCustomerResponse>.Failure($"Customer with ID = {id} is not found.");
            }

            return GenericResult<GetCustomerResponse>.Success(customer);
        }

        public async Task<GenericResult<GetCustomerResponse>> CreateAsync(CreateCustomerRequest request)
        {
            var customer = new Customer { Name = request.Name, Email = request.Email };

            dbContext.Customers.Add(customer);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Customer created with ID = {Id}.", customer.Id);
            return GenericResult<GetCustomerResponse>.Success(mapper.Map<GetCustomerResponse>(customer));
        }

        public async Task<Result> UpdateAsync(int id, UpdateCustomerRequest request)
        {
            var customer = await dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if (customer is null)
            {
                logger.LogWarning("Customer with ID = {Id} is not found for update.", id);
                return Result.Failure($"Customer with ID = {id} is not found.");
            }

            customer.Name = request.Name;
            customer.Email = request.Email;
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Customer with ID = {Id} updated.", id);
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var customer = await dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if (customer is null)
            {
                logger.LogWarning("Customer with ID = {Id} is not found for delete.", id);
                return Result.Failure($"Customer with ID = {id} is not found.");
            }

            dbContext.Customers.Remove(customer); // soft delete via interceptor
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Customer with ID = {Id} deleted (soft).", id);
            return Result.Success();
        }
    }
}
