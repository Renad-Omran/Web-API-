using AutoMapper;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;

namespace WebApplication1.Helper
{
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            CreateMap<Category, GetCategoryReponse>().ReverseMap();
        }
    }
}
