using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order;
using Talabat.Repository.Data.Configurations;

namespace Talabat.Repository.Data
{
    public class StoreDbContext:DbContext//First we must install Sql Server Package
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options):base(options)
        {
            
        }
        //inseted of  OnConfiguring => inject DbContextOptions in constructor 
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // To Apply Configuration=> We can do this foreach Configuration class
            //modelBuilder.ApplyConfiguration(new ProductConfiguration());
            //modelBuilder.ApplyConfiguration(new ProductCategoryConfiguration());
            //modelBuilder.ApplyConfiguration(new ProductBrandConfiguration());
            //-------------------------OR--------------------------
            // We can use this method and it will  Apply Configuration foreach Configuration class
            // that implement IEntityTypeConfiguration
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);

        }

        #region DbSet => Tables in DB

        //This Classes in different project so we need to add refrence  
        public DbSet<Product> products{ get; set; }
        public DbSet<ProductCategory> productCategories{ get; set; }
        public DbSet<ProductBrand> productBrands{ get; set; }
        public DbSet<Order> Orders { get; set; }    
        public DbSet<OrderItem> OrderItems { get; set; }    
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }    
        #endregion
    }
}
