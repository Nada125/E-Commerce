using AutoMapper;
using E_Commerce.API.DTOs;
using E_Commerce.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace E_Commerce.API.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(d => d.ProductBrand, O => O.MapFrom(s => s.ProductBrand.Name))
                .ForMember(d => d.ProductType, O => O.MapFrom(s => s.ProductType.Name));

            CreateMap<Brand, BrandDto>();

            CreateMap<ProductType, TypeDto>();

        }
       
    }
}
