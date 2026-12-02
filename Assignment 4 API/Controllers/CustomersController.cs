using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos.CustomerDtos;
using WebApplication1.Filters;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(ExceptionHandlingFilter))] // MVC-level exception handling for every action in this controller
    public class CustomersController(ICustomerService service) : ControllerBase
    {
        [HttpGet]
        [ServiceFilter(typeof(ActionTimingFilter))]    // measures how long GetAll takes
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? searchTerm = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))] // logs before and after the action
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerRequest request)
        {
            var result = await service.CreateAsync(request);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result)
                : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCustomerRequest request)
        {
            var result = await service.UpdateAsync(id, request);
            return result.IsSuccess ? NoContent() : NotFound(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return result.IsSuccess ? NoContent() : NotFound(result);
        }
    }
}
