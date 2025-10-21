using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Domain.Exceptions.Product;
using Services.Abstractions;
using Services.Specification;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductServices (IUintOfWork uintOfWork,IMapper mapper) : IProductServices
    {
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandAsync()
        {
            //1-Retrieve All Brands => UintOfWork
            var brand = await uintOfWork.GetRepositry<ProductBrand,int>().GetAllAsync(false);
            //2-Map To Brand ResultDto =>IMApper
            var brandresult=mapper.Map<IEnumerable<BrandResultDto>>(brand);
            //3-return
            return brandresult;
           
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters)
        {
            var product = await uintOfWork.GetRepositry<Product, int>().GetAllWithSpecificationsAsync(new ProductWithBrandAndProductSpecification(parameters));
            var productresult = mapper.Map<IEnumerable<ProductResultDto>>(product);
            //return productresult;
            var count=productresult.Count();
            var TotalCount = await uintOfWork.GetRepositry<Product, int>().CountAsync(new ProductCountSpecifications(parameters));
            var result = new PaginatedResult<ProductResultDto>
                (
                parameters.Pageindex,
                parameters.PageSize,
                TotalCount,
                productresult
                );
            return result;

        }

        public async Task<IEnumerable<TypeResultDto>> GetAllTypesAsync()
        {
            var types =await uintOfWork.GetRepositry<ProductType, int>().GetAllAsync(false);
            var typeresult = mapper.Map<IEnumerable<TypeResultDto>>(types);
            return typeresult;
        }

        public async Task<ProductResultDto?> GetProductByIdAsync(int id)
        {
            var productbyid = await uintOfWork.GetRepositry<Product, int>().GetByidWithSpecificationsAsync(new ProductWithBrandAndProductSpecification(id));
            return productbyid is null?throw new ProductNotFoundException(id):mapper.Map<ProductResultDto>(productbyid);
           

        }
    }
}
