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
    public class ProductWithBrandAndProductSpecification:Specifications<Product>
    {
        //Use To Retrive Product By Id:

        public ProductWithBrandAndProductSpecification(int id) :base(product=>product.Id==id)
        {
            AddInclude(product => product.ProductBrand);
            AddInclude(product => product.ProductType);


        }
        //Used for Get All Products
        public ProductWithBrandAndProductSpecification(ProductSpecificationParameters parameters) : base(product=>
        (!parameters.BrandId.HasValue||product.BrandId== parameters.BrandId.Value)&&
        (!parameters.TypeId.HasValue||product.TypeId== parameters.TypeId.Value)&&
        (string.IsNullOrWhiteSpace(parameters.Search) ||product.Name.ToLower().Contains(parameters.Search.ToLower().Trim())))
        {
            AddInclude(product => product.ProductBrand);
            AddInclude(product => product.ProductType);
            ApplyPagination(parameters.Pageindex, parameters.PageSize);


            #region Sort
           if (parameters.sort is not null)
            {
                switch (parameters.sort) 
                {
                    case productSpecificationSort.NameAsc:
                        SetOrderBy(product => product.Name);
                        break;
                    case productSpecificationSort.NameDesc:
                        SetOrderByDescending(product => product.Name);
                        break;
                    case productSpecificationSort.PriceAsc:
                        SetOrderBy(product => product.Price);
                        break;
                    case productSpecificationSort.PriceDesc:
                        SetOrderByDescending(product => product.Price);
                        break;
                }

            }

            #endregion
        }









    }
}
