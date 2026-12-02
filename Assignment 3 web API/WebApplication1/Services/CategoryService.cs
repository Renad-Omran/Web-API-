using AutoMapper;
using Azure;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;
using WebApplication1.Repositories;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public class CategoryService(IGenericRepositroy<Category> repositroy, IMapper mapper) : ICategoryService
    {
        public async Task<Category> CreateAsync(Category entity)
            => await repositroy.CreateAsync(entity);

        public async Task<bool> DeleteAsync(int id)
            => await repositroy.DeleteAsync(id);

        public async Task<IEnumerable<Category>> GetAllAsync()
            => await repositroy.GetAllAsync();

        public async Task<GenericResult<GetCategoryReponse>?> GetByIdAsync(int id)
        {
            var entity = await repositroy.GetByIdAsync(id);
            GenericResult<GetCategoryReponse>? result;
            if (entity is null)
            {
                result = GenericResult<GetCategoryReponse>.Failure($"Category with Id = {id} is not found.");
            }
            else
            {
                var response = mapper.Map<GetCategoryReponse>(entity);
                result = GenericResult<GetCategoryReponse>.Success(response);
            }
            return result;
        }

        public async Task<bool> UpdateAsync(Category entity)
            => await repositroy.UpdateAsync(entity);
    }
}
