using Domain.Contracts;
using Domain.Entities;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specification
{
    public class ProductCountSpecifications:Specifications<Product>
    {

        public ProductCountSpecifications(ProductSpecificationParameters parameters) : base
            (product =>
            (!parameters.BrandId.HasValue||product.BrandId==parameters.BrandId.Value)&&
            (!parameters.TypeId.HasValue || product.TypeId == parameters.TypeId.Value)&&
                    (string.IsNullOrWhiteSpace(parameters.Search) || product.Name.ToLower().Contains(parameters.Search.ToLower().Trim()))
            )
        { }



    }
}
