using AutoMapper;
using Domain.Entities;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfile
{
    internal class MappingProfile :Profile
    {
       public MappingProfile() 
        {
            CreateMap<Product, ProductResultDto>()
                .ForMember(d => d.BrandName, option => option.MapFrom(s => s.ProductBrand.Name))
                .ForMember(d => d.TypeName, option => option.MapFrom(s => s.ProductType.Name))
                .ForMember(d => d.PictureUrl, options => options.MapFrom<pictureResolver>());

            CreateMap<ProductBrand, BrandResultDto>();
            CreateMap<ProductType, TypeResultDto>();


        }
    }
}
