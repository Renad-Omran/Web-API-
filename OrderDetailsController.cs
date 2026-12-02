using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication1.Data;
using WebApplication1.Dtos.OrderDetailDtos;
using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Entities;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController(ApplicationDbContext dbContext) : ControllerBase
    {
        private static readonly Expression<Func<OrderDetail, GetOrderDetailResponse>> ToResponse =
            od => new GetOrderDetailResponse
            {
                OrderId = od.OrderId,
                ProductId = od.ProductId,
                ProductName = od.Product.Name,
                Quantity = od.Quantity
            };

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var details = await dbContext.OrderDetails
                .AsNoTracking()
                .Select(ToResponse)
                .ToListAsync();

            return Ok(details);
        }

        [HttpGet("{orderId:int}/{productId:int}")]
        public async Task<IActionResult> GetByKey(int orderId, int productId)
        {
            var detail = await dbContext.OrderDetails
                .AsNoTracking()
                .Where(od => od.OrderId == orderId && od.ProductId == productId)
                .Select(ToResponse)
                .FirstOrDefaultAsync();

            if (detail is null)
                return NotFound($"OrderDetail with OrderId = {orderId} and ProductId = {productId} is not found.");

            return Ok(detail);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDetailRequest request)
        {
            if (request.Quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");

            var orderExists = await dbContext.Orders.AnyAsync(o => o.Id == request.OrderId);
            if (!orderExists)
                return BadRequest($"Order with ID = {request.OrderId} is not found.");

            var productExists = await dbContext.Products.AnyAsync(p => p.Id == request.ProductId);
            if (!productExists)
                return BadRequest($"Product with ID = {request.ProductId} is not found.");

            var alreadyExists = await dbContext.OrderDetails
                .AnyAsync(od => od.OrderId == request.OrderId && od.ProductId == request.ProductId);
            if (alreadyExists)
                return Conflict("This product is already in the order. Use PUT to change its quantity.");

            var detail = new OrderDetail
            {
                OrderId = request.OrderId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            await dbContext.OrderDetails.AddAsync(detail);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByKey),
                new { orderId = detail.OrderId, productId = detail.ProductId },
                new { detail.OrderId, detail.ProductId, detail.Quantity });
        }

        [HttpPut("{orderId:int}/{productId:int}")]
        public async Task<IActionResult> Update(int orderId, int productId, UpdateOrderDetailRequest request)
        {
            if (request.Quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");

            var detail = await dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == productId);

            if (detail is null)
                return NotFound($"OrderDetail with OrderId = {orderId} and ProductId = {productId} is not found.");

            detail.Quantity = request.Quantity;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{orderId:int}/{productId:int}")]
        public async Task<IActionResult> Delete(int orderId, int productId)
        {
            var detail = await dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == productId);

            if (detail is null)
                return NotFound($"OrderDetail with OrderId = {orderId} and ProductId = {productId} is not found.");

            dbContext.OrderDetails.Remove(detail); // hard delete: OrderDetail isn't a BaseEntity
            await dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
