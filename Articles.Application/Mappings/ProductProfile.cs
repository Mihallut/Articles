using Articles.Application.Contracts.Products;
using Articles.Domain.Entities;
using AutoMapper;

namespace Articles.Application.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}
