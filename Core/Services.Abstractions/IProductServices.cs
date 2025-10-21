using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IProductServices
    {
        //get All Product
        public Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters);
        //get all Brands
        public Task<IEnumerable<BrandResultDto>> GetAllBrandAsync();
        //get all types
        public Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
        // Get Product By Id
        public Task<ProductResultDto?> GetProductByIdAsync(int id);
    }
}
