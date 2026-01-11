using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications.Products_Specs;

namespace Talabat.Core.Specifications
{

    //This class to count product in DB After Filter it using Brand or Category
    //We don't use ProductWithBrandAndCategorySpecifications because it's has unnecessary Quries
    public class ProductWithCountSpecifications : BaseSpecifications<Product>
    {
        public ProductWithCountSpecifications(ProductSpecParams productSpec) 
            : base(P =>// Chain Paramter constructor if we have Filtration
            (!productSpec.BrandId.HasValue || P.BrandId == productSpec.BrandId.Value) &&
            (!productSpec.CategoryId.HasValue || P.CategoryId == productSpec.CategoryId.Value)
              )
        {
            
        }
    }
}
