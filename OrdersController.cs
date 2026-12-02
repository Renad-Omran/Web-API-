using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication1.Data;
using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Entities;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(ApplicationDbContext dbContext) : ControllerBase
    {
        private static readonly Expression<Func<Order, GetOrderResponse>> ToResponse =
            o => new GetOrderResponse
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer.Name,
                Items = o.OrderDetails.Select(od => new GetOrderDetailResponse
                {
                    OrderId = od.OrderId,
                    ProductId = od.ProductId,
                    ProductName = od.Product.Name,
                    Quantity = od.Quantity
                }).ToList()
            };

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await dbContext.Orders
                .AsNoTracking()
                .Select(ToResponse)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await dbContext.Orders
                .AsNoTracking()
                .Where(o => o.Id == id)
                .Select(ToResponse)
                .FirstOrDefaultAsync();

            if (order is null)
                return NotFound($"Order with ID = {id} is not found.");

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderRequest request)
        {
            var customerExists = await dbContext.Customers.AnyAsync(c => c.Id == request.CustomerId);
            if (!customerExists)
                return BadRequest($"Customer with ID = {request.CustomerId} is not found.");

            var order = new Order { CustomerId = request.CustomerId, OrderDate = request.OrderDate };

            await dbContext.Orders.AddAsync(order);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = order.Id },
                new { order.Id, order.OrderDate, order.CustomerId });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateOrderRequest request)
        {
            var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order is null)
                return NotFound($"Order with ID = {id} is not found.");

            var customerExists = await dbContext.Customers.AnyAsync(c => c.Id == request.CustomerId);
            if (!customerExists)
                return BadRequest($"Customer with ID = {request.CustomerId} is not found.");

            order.CustomerId = request.CustomerId;
            order.OrderDate = request.OrderDate;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order is null)
                return NotFound($"Order with ID = {id} is not found.");

            dbContext.Orders.Remove(order); // soft delete
            await dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
