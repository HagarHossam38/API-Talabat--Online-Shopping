using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order;

namespace Talabat.Repository.Data
{
    //Helper Class
    public static class StoreDbContextSeed
    {
        //Seed Data
        //Call it after Update DB
        public static async Task SeedAsync(StoreDbContext _context)
        {
            // We need to get data from file and insert it in DB
            //So we need to use StoreDbContext class
            //(because this class can deal with Db)
            //========================

            #region ProductBrand Seeding
            //---

            if (_context.productBrands.Count() == 0){
                //1) Get Data from Json File
                //Default Directory bta3i w na 3amla run bkon fi BIN 
                // fa hn7ot .. 3shan y5rog bara
                var ProductsBrandDate = File.ReadAllText("../Talabat.Repository/Data/DateSeed/brands.json");//path
                Console.WriteLine(ProductsBrandDate);

                //2) Convert Json String to the needed type 

                var ProductsBrand = JsonSerializer.Deserialize<List<ProductBrand>>(ProductsBrandDate);
                if (ProductsBrand?.Count > 0)
                {
                    foreach (var Brand in ProductsBrand)
                    {
                        _context.Set<ProductBrand>().Add(Brand);
                    }

                    await _context.SaveChangesAsync();
                }
            }
            #endregion

            //========================

            #region ProductBrand Seeding
            //---

            if (_context.productCategories.Count() == 0)
            {
                //1) Get Data from Json File
                //Default Directory bta3i w na 3amla run bkon fi BIN 
                // fa hn7ot .. 3shan y5rog bara
                var ProductsCategoriesDate = File.ReadAllText("../Talabat.Repository/Data/DateSeed/categories.json");//path



                //Haigebly kol el file k string=> m7tagen nbd2 n3mlu parsing ll list of products
                //2) Convert Json String to the needed type 
                /*JsonSerializer.Serialize() ;*///convert to json
                var ProductsCategories = JsonSerializer.Deserialize<List<ProductCategory>>(ProductsCategoriesDate);
                if (ProductsCategories?.Count > 0)
                {
                    foreach (var Category in ProductsCategories)
                    {
                        _context.Set<ProductCategory>().Add(Category);
                    }

                    await _context.SaveChangesAsync();
                }
            }
            #endregion
            //========================





            //lw bad2na b product haidy error 3shan FK
            #region Product Seeding
            //---
            if (_context.products.Count() == 0)
            {


                //1) Get Data from Json File
                //Default Directory bta3i w na 3amla run bkon fi BIN 
                // fa hn7ot .. 3shan y5rog bara
                var ProductsDate = File.ReadAllText("../Talabat.Repository/Data/DateSeed/products.json");//path
                Console.WriteLine(ProductsDate);


                //Haigebly kol el file k string=> m7tagen nbd2 n3mlu parsing ll list of products
                //2) Convert Json String to the needed type 
                /*JsonSerializer.Serialize() ;*///convert to json
                var products = JsonSerializer.Deserialize<List<Product>>(ProductsDate);
                if (products?.Count > 0)
                {
                    foreach (var product in products)
                    {
                        _context.Set<Product>().Add(product);
                    }

                    await _context.SaveChangesAsync();
                }
            }
            #endregion



            if (_context.DeliveryMethods.Count() == 0)
            {
                //1) Get Data from Json File
                //Default Directory During runtime => BIN 
                // Put .. To make it get out of pin
                var DeliveryDate = File.ReadAllText("../Talabat.Repository/Data/DateSeed/delivery.json");//path
                Console.WriteLine(DeliveryDate);


               
                //2) Convert Json String to the needed type 
                /*JsonSerializer.Serialize() ;*///convert to json
                var DeliverMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(DeliveryDate);
                if (DeliverMethods?.Count > 0)
                {
                    foreach (var Method in DeliverMethods)
                    {
                        _context.Set<DeliveryMethod>().Add(Method);
                    }

                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
