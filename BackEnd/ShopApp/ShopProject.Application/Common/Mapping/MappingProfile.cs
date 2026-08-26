using AutoMapper;
using ShopProject.Application.Features.Categories;
using ShopProject.Application.Features.Categories.Commands;
using ShopProject.Application.Features.Customers.Commands;
using ShopProject.Application.Features.Customers.Queries;
using ShopProject.Application.Features.Orders;
using ShopProject.Application.Features.Products;
using ShopProject.Application.Features.Products.Commands;
using ShopProject.Domain.Entities;

namespace ShopProject.Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDTO>()
                .ForCtorParam("Id", opt => opt.MapFrom(src => src.Id))
                .ForCtorParam("Name", opt => opt.MapFrom(src => src.Name))
                .ForCtorParam("Description", opt => opt.MapFrom(src => src.Description))
                .ForCtorParam("Price", opt => opt.MapFrom(src => src.Price))
                .ForCtorParam("CategoryId", opt => opt.MapFrom(src => src.CategoryId))
                .ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForCtorParam("Stock", opt => opt.MapFrom(src => src.Stock))
                .ForCtorParam("Barcode", opt => opt.MapFrom(src => src.Barcode));

            CreateMap<UpdateProductCommand, Product>();
            CreateMap<UpdateCategoryCommand, Category>();
            CreateMap<UpdateCustomerCommand, Customer>();

            CreateMap<Product, ProductShortDto>();
            CreateMap<Product, ProdctShortDTO>();
            CreateMap<Category, CategoryDTO>();
            CreateMap<Customer, CustomerDTO>();

            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalPrice))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.Name : string.Empty))
                .ForMember(dest => dest.DiscountCode, opt => opt.MapFrom(src => src.Discount != null ? src.Discount.Code : null))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : string.Empty));

            CreateMap<Product, ProductBarcodeDTO>();
        }
    }
}
