using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Filters;

namespace WebApplication1.Controllers
{
    // Demo-only endpoints. Remove before final submission if the assignment does not require them.
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        [HttpGet("slow")]
        [ServiceFilter(typeof(ActionTimingFilter))]
        public async Task<IActionResult> Slow()
        {
            await Task.Delay(1500);
            return Ok(new { Message = "Finished after a 1.5 second delay." });
        }

        [HttpGet("throw")]
        [ServiceFilter(typeof(ExceptionHandlingFilter))]
        public IActionResult Throw()
        {
            throw new InvalidOperationException("Demo exception to test the exception handling.");
        }

        [HttpGet("no-cors")]
        [DisableCors]
        public IActionResult NoCors()
        {
            return Ok(new { Message = "CORS is disabled on this endpoint." });
        }

        // Shows the claims that the JWT carried, so you can see the token contents.
        [HttpGet("secure")]
        [Authorize]
        public IActionResult Secure()
        {
            return Ok(new
            {
                Email = User.FindFirst(ClaimTypes.Email)?.Value,
                Roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
            });
        }

        [HttpGet("admin-only")]
        [Authorize(Roles = IdentitySeeding.AdminRole)]
        public IActionResult AdminOnly()
        {
            return Ok(new { Message = "You are an Admin." });
        }
    }
}
