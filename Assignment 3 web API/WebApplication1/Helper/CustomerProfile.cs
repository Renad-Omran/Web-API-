using AutoMapper;
using WebApplication1.Dtos.CustomerDtos;
using WebApplication1.Entities;

namespace WebApplication1.Helper
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Customer, GetCustomerResponse>();
        }
    }
}
