using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Filters;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public class OrdersController(IOrderService service) : ControllerBase
    {
        [HttpGet]
        [ServiceFilter(typeof(ActionTimingFilter))]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? customerId = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm, customerId, fromDate, toDate);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        public async Task<IActionResult> Create(CreateOrderRequest request)
        {
            var result = await service.CreateAsync(request);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result)
                : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateOrderRequest request)
        {
            var result = await service.UpdateAsync(id, request);
            return result.IsSuccess ? NoContent() : NotFound(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = IdentitySeeding.AdminRole)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return result.IsSuccess ? NoContent() : NotFound(result);
        }
    }
}
