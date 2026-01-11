using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Order
{
    public class DeliveryMethod : BaseEntity//inherit Id from BaseEntity

    {
       
        public DeliveryMethod(string shortName, string description, string deliveryTime, decimal cost)
        {
            ShortName = shortName;
            Description = description;
            DeliveryTime = deliveryTime;
            Cost = cost;
        }

        //Depending on DeliveryMethod cost will be change
        public string ShortName {  get; set; }
        public string Description {  get; set; }
        public string DeliveryTime {  get; set; }
        public decimal Cost {  get; set; }
    
    }
}
