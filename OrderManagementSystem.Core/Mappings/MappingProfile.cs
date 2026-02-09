using AutoMapper;
using OrderManagementSystem.Business.Dtos;
using OrderManagementSystem.Data.Entities;

namespace OrderManagementSystem.Business.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<Customer, CustomerDto>();
            CreateMap<CreateCustomerDto, Customer>();
            CreateMap<Customer, CustomerSimpleDto>();
            CreateMap<Customer, CustomerWithOrdersDto>();


            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductDto, Product>();


            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));
            CreateMap<Order, OrderSimpleDto>();


            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Product.Code))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
            CreateMap<CreateOrderItemDto, OrderItem>();


            CreateMap<AppUser, UserDto>();
            CreateMap<CreateUserDto, AppUser>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); // Хеш пароля обрабатывается отдельно
        }
    }
}