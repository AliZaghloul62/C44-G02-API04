using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductSpecificationParameters
    {
        private const int MaximumPageSize = 10;
        private const int DefaultPageSize = 10;

        public int? TypeId { get; set; }
        public int? BrandId { get; set; }

        public productSpecificationSort? sort { get; set; }

        public int Pageindex { get; set; } = 1;
        private int _PageSize;

        public int PageSize
        {
            get => _PageSize;
            set=>_PageSize= value>MaximumPageSize? MaximumPageSize : value;
        }
        public string? Search { get; set; }



    }

    public enum productSpecificationSort
    {
        NameAsc,
        NameDesc,
        PriceAsc,
        PriceDesc,
    }

}
