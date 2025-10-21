using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;
using Shared.ErrorModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PersentationLayer
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController (IServicesManager servicesManager) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductResultDto>>> GetAllProduct([FromQuery]ProductSpecificationParameters parameters) 
        {

            var products= await servicesManager.productServices.GetAllProductsAsync(parameters);
            return Ok(products);
        }

        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrands()
        {

            var Brands = await servicesManager.productServices.GetAllBrandAsync();
            return Ok(Brands);
        }

        [HttpGet("Type")]
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypes()
        {

            var types = await servicesManager.productServices.GetAllTypesAsync();
            return Ok(types);
        }
        [ProducesResponseType(typeof(ErrorDetails),(int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ErrorDetails), (int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType(typeof(ValidationErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ProductResultDto), (int)HttpStatusCode.OK)]



        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResultDto>> GetProductById(int id)
        {

            var productbyid = await servicesManager.productServices.GetProductByIdAsync(id);
            return Ok(productbyid);
        }

    }
}
