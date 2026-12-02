using AutoMapper;
using WebApplication1.Dtos.OrderDtos;
using WebApplication1.Entities;

namespace WebApplication1.Helper
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderDetail, GetOrderDetailResponse>()
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name));

            CreateMap<Order, GetOrderResponse>()
                .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.Name))
                .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderDetails));
        }
    }
}
