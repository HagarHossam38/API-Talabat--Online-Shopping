using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Specifications.Products_Specs
{
    public class ProductSpecParams //Class that contains Paramters of getProduct fn
    {
        private string? search;

        public string? Search
        {
            get { return search; }
            set { search = value.ToLower(); }
        }

        public int PageIndex { get; set; } = 1;//Default value page number=1
        private const int MaxPageSize=5;
        public int pageSize=MaxPageSize;//must has value not nullable
        public int PageSize {
            get { return pageSize; }

            set { pageSize=value>MaxPageSize? MaxPageSize:value; }
        }


            
        public string? sort { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
 

    }
}
