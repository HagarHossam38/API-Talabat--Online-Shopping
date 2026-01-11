using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Order;

using Order = Talabat.Core.Entities.Order.Order;


namespace Talabat.Core.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order?> Create_Order(string BuyerEmail, string BasketId, int DeliveryMethodId, Address ShippingAddress);
        Task<IReadOnlyList<Order>?> GetOrdersForSpecificUserAsync(string BuyerEmail);
        Task<Order?> GetOrderByIDForSpecificUserAsync(string BuyerEmail,int OrderId);
    }
}
