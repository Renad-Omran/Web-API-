using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Dtos.AccountDtos;
using WebApplication1.Entities;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService,
        ILogger<AccountController> logger) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName
            };

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Every self-registered account gets the "User" role. Admins come from the seeder.
            await userManager.AddToRoleAsync(user, IdentitySeeding.UserRole);

            logger.LogInformation("User {Email} registered.", request.Email);
            return Ok(new { user.Id, user.Email, user.FullName });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginRequest request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return Unauthorized("Invalid email or password.");

            // lockoutOnFailure: true locks the account after repeated wrong passwords (Identity default policy).
            var signInResult = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (signInResult.IsLockedOut)
                return StatusCode(StatusCodes.Status423Locked, "Account is locked. Try again later.");

            if (!signInResult.Succeeded)
                return Unauthorized("Invalid email or password.");

            var roles = await userManager.GetRolesAsync(user);
            var token = jwtService.GenerateToken(user, roles);

            logger.LogInformation("User {Email} logged in.", request.Email);
            return Ok(new { Token = token, Roles = roles });
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return Unauthorized();

            var roles = await userManager.GetRolesAsync(user);
            return Ok(new { user.Id, user.Email, user.FullName, Roles = roles });
        }
    }
}
