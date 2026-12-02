using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;
using WebApplication1.Results;

namespace WebApplication1.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CategoryRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<IEnumerable<Category>> GetAllAsync()
            => await _dbContext.Categories.ToListAsync();
        public async Task<PaginatedList<Category>> GetAllAsync(int pageNumber, int PageSize, string? searchTerm)
        {
            List<Category> categories;
            var totalCount = 0;
            if (searchTerm is not null)
            {
                categories = _dbContext.Set<Category>()
                    .Where(c => c.Name.Contains(searchTerm))
                    .Skip((pageNumber - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();

                totalCount = await _dbContext.Categories.CountAsync(p => p.Name.Contains(searchTerm));
            }
            else
            {
                categories = _dbContext.Set<Category>()
                    .Skip((pageNumber - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();
                totalCount = await _dbContext.Categories.CountAsync();
            }
            var paginatedList = new PaginatedList<Category>()
            {
                PageSize = PageSize,
                PageNumber = pageNumber,
                TotalRecords = totalCount,
                TotalPage = (int)Math.Ceiling(totalCount / ((double)pageNumber * PageSize)),
                Data = categories
            };
            return paginatedList;
        }

        public async Task<Category?> GetByIdAsync(int id)
            => await _dbContext.Categories.FindAsync(id);

        public async Task<Category> CreateAsync(Category category)
        {
            await _dbContext.Categories.AddAsync(category);
            await _dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            var entity = GetByIdAsync(category.Id);

            if (entity == null)
                return false;

            _dbContext.Categories.Update(category);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);

            if (entity is null)
                return false;

            _dbContext.Categories.Remove(entity);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
