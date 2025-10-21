using AutoMapper;
using Domain.Entities;
using Shared;
using Microsoft.Extensions.Configuration;
namespace Services.MappingProfile
{
    internal class pictureResolver(IConfiguration configuration) : IValueResolver<Product, ProductResultDto, string>
    {
        public string Resolve(Product source, ProductResultDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source.PictureUrl))
            {
                return string.Empty;
            }
            return $"{configuration["BaseUrl"]}{source.PictureUrl}";
        }
    }
}
