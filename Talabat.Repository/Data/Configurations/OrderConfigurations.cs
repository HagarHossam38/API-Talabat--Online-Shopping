using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Order;

namespace Talabat.Repository.Data.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        { 
            builder.Property(O=>O.SubTotal).HasColumnType("decimal(18,2)");


            builder.Property(O => O.Status)
                .HasConversion(OStatuse => OStatuse.ToString()
                , OStatuse => (OrderStatus)Enum.Parse(typeof(OrderStatus),OStatuse));

            builder.OwnsOne(O => O.ShippingAddress,SA=>SA.WithOwner());
            //To make col in oreder table for shipping address info


            builder.HasOne(O=>O.DeliveryMethod).WithMany().OnDelete(DeleteBehavior.SetNull);

        }
    }
}
