using AutoMapper;
using RestorantApi.DTOs.ProductDtos;
using RestorantApi.Modules;

namespace RestorantApi.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductResponseDto>();
            CreateMap<ProductUpdateDto, Product>();
            CreateMap<ProductCreateDto, Product>();
        }
    }
}