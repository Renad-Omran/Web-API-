using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Filters;

namespace WebApplication1.Controllers
{
    // Demo-only endpoints for showing middleware, filters and CORS.
    // Remove this controller before final submission if the assignment does not require it.
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        // Slow endpoint: ActionTimingFilter shows how long the action takes.
        [HttpGet("slow")]
        [ServiceFilter(typeof(ActionTimingFilter))]
        public async Task<IActionResult> Slow()
        {
            await Task.Delay(1500);
            return Ok(new { Message = "Finished after a 1.5 second delay." });
        }

        // Throwing endpoint: ExceptionHandlingFilter / ExceptionHandlingMiddleware turn this into a ProblemDetails response.
        [HttpGet("throw")]
        [ServiceFilter(typeof(ExceptionHandlingFilter))]
        public IActionResult Throw()
        {
            throw new InvalidOperationException("Demo exception to test the exception handling.");
        }

        // Shows that [DisableCors] on an endpoint overrides the global CORS policy.
        [HttpGet("no-cors")]
        [DisableCors]
        public IActionResult NoCors()
        {
            return Ok(new { Message = "CORS is disabled on this endpoint." });
        }
    }
}
