using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications;
using Talabat.Core.Specifications.Products_Specs;

namespace Talabat.Core.Products_Specs
{
    //using this class we will introdue our includes
    //This class is the one that create our queries 
    public class ProductWithBrandAndCategorySpecifications:BaseSpecifications<Product>
    {
        //This constructor will be used  for creating object for GetAllProduct fn

        //includes
        public ProductWithBrandAndCategorySpecifications(ProductSpecParams productSpec) 

            :base(P =>// Chain Paramter constructor if we have Filtration
            (string.IsNullOrEmpty(productSpec.Search)||P.Name.ToLower().Contains(productSpec.Search))&&
            (!productSpec.BrandId.HasValue||  P.BrandId== productSpec.BrandId.Value) &&
            (!productSpec.CategoryId.HasValue|| P.CategoryId == productSpec.CategoryId.Value)
              )
        { 

            Includes.Add(P => P.Brand);
            Includes.Add(P => P.Category);
            if (!string.IsNullOrEmpty(productSpec.sort)){
                switch (productSpec.sort)
                {
                    case "priceAsc":
                        AddOrderBy(P => P.Price);
                        break;
                    case "priceDesc":
                        AddOrderByDesc(P => P.Price);
                        break;
                    default:
                        AddOrderBy(P=>P.Name);
                        break;   

                }
            }

            else  { AddOrderBy(P => P.Name); }
            
            ApplyPagination(productSpec.PageSize * (productSpec.PageIndex - 1), productSpec.pageSize);
        }

        //Where&includesS
        public ProductWithBrandAndCategorySpecifications(int id):base(P=>P.Id==id)
        {
            
        }
    }
}
