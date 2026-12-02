using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Dtos.OrderDetailDtos;
using WebApplication1.Filters;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public class OrderDetailsController(IOrderDetailService service) : ControllerBase
    {
        [HttpGet]
        [ServiceFilter(typeof(ActionTimingFilter))]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? orderId = null,
            [FromQuery] int? productId = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, orderId, productId);
            return Ok(result);
        }

        [HttpGet("{orderId:int}/{productId:int}")]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        public async Task<IActionResult> GetByKey(int orderId, int productId)
        {
            var result = await service.GetByKeyAsync(orderId, productId);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDetailRequest request)
        {
            var result = await service.CreateAsync(request);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetByKey),
                    new { orderId = result.Value!.OrderId, productId = result.Value.ProductId }, result)
                : BadRequest(result);
        }

        [HttpPut("{orderId:int}/{productId:int}")]
        public async Task<IActionResult> Update(int orderId, int productId, UpdateOrderDetailRequest request)
        {
            var result = await service.UpdateAsync(orderId, productId, request);
            return result.IsSuccess ? NoContent() : NotFound(result);
        }

        [HttpDelete("{orderId:int}/{productId:int}")]
        [Authorize(Roles = IdentitySeeding.AdminRole)]
        public async Task<IActionResult> Delete(int orderId, int productId)
        {
            var result = await service.DeleteAsync(orderId, productId);
            return result.IsSuccess ? NoContent() : NotFound(result);
        }
    }
}
