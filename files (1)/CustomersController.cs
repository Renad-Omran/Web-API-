using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication1.Data;
using WebApplication1.Dtos.CustomerDtos;
using WebApplication1.Entities;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(ApplicationDbContext dbContext) : ControllerBase
    {
        private static readonly Expression<Func<Customer, GetCustomerResponse>> ToResponse =
            c => new GetCustomerResponse { Id = c.Id, Name = c.Name, Email = c.Email };

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await dbContext.Customers
                .AsNoTracking()
                .Select(ToResponse)
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await dbContext.Customers
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(ToResponse)
                .FirstOrDefaultAsync();

            if (customer is null)
                return NotFound($"Customer with ID = {id} is not found.");

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerRequest request)
        {
            var customer = new Customer { Name = request.Name, Email = request.Email };

            await dbContext.Customers.AddAsync(customer);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = customer.Id },
                new GetCustomerResponse { Id = customer.Id, Name = customer.Name, Email = customer.Email });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCustomerRequest request)
        {
            var customer = await dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if (customer is null)
                return NotFound($"Customer with ID = {id} is not found.");

            customer.Name = request.Name;
            customer.Email = request.Email;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if (customer is null)
                return NotFound($"Customer with ID = {id} is not found.");

            dbContext.Customers.Remove(customer); // SoftDeleteInterceptor turns this into IsDeleted = true
            await dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
