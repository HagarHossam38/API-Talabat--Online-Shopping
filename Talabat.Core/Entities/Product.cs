using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities
{
    public class Product: BaseEntity
    {
        
            public string Name { get; set; }
        
            public string Description { get; set; }
            public string PictureUrl { get; set; }
            public decimal Price { get; set; }

        // Product=Brand relationship
        public int BrandId { get; set; } //FK

        //Hena msh hai3tbr en da navigational property 3shan esmu msh zai esm el class
        // So we should handle it using class Configuration|| Fluent API
        public ProductBrand Brand { get; set; }

        // Product=Category relationship
        public int CategoryId { get; set; } //FK
        public ProductCategory Category { get; set; }

        //Msh m7tagen n3ml inverse navigational property 3nd ba2y el classes


    }
}
