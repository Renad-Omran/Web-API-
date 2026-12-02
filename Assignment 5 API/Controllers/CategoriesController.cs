using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication1.Data;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;
using WebApplication1.Filters;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public class CategoriesController(ApplicationDbContext dbContext) : ControllerBase
    {
        private static readonly Expression<Func<Category, GetCategoryReponse>> ToResponse =
            c => new GetCategoryReponse { Id = c.Id, Name = c.Name };

        [HttpGet]
        [ServiceFilter(typeof(ActionTimingFilter))]
        public async Task<IActionResult> GetAll()
        {
            var categories = await dbContext.Categories
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .Select(ToResponse)
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await dbContext.Categories
                .AsNoTracking()
                .Where(c => c.Id == id && !c.IsDeleted)
                .Select(ToResponse)
                .FirstOrDefaultAsync();

            if (category is null)
                return NotFound($"Category with ID = {id} is not found.");

            return Ok(category);
        }

        [HttpPost]
        [Authorize(Roles = IdentitySeeding.AdminRole)]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var category = new Category { Name = request.Name };

            await dbContext.Categories.AddAsync(category);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = category.Id },
                new GetCategoryReponse { Id = category.Id, Name = category.Name });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = IdentitySeeding.AdminRole)]
        public async Task<IActionResult> Update(int id, UpdateCategoryRequest request)
        {
            var category = await dbContext.Categories
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category is null)
                return NotFound($"Category with ID = {id} is not found.");

            category.Name = request.Name;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = IdentitySeeding.AdminRole)]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await dbContext.Categories
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category is null)
                return NotFound($"Category with ID = {id} is not found.");

            dbContext.Categories.Remove(category); // soft delete
            await dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
