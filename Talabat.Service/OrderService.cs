using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Identity;
using Talabat.Core.Entities.Order;
using Talabat.Core.Repositories.Interfaces;
using Talabat.Core.Services.Interfaces;
using Talabat.Core.Specifications.Order_Specs;
using Order = Talabat.Core.Entities.Order.Order;
namespace Talabat.Service
{
    public class OrderService : IOrderService
    {
        #region Before UnitOfwork
        //public OrderService(

        //    IBasketRepository basketRepository,
        //    IGenericRepository<Product>ProductRepo,
        //    IGenericRepository<DeliveryMethod> DeliveryMethodRepo,
        //    IGenericRepository<Order> OrderRepo)
        //{
        //    _BasketRepository = basketRepository;
        //    _ProductRepo = ProductRepo;
        //    _DeliveryMethodRepo = DeliveryMethodRepo;
        //    _OrderRepo = OrderRepo;
        //}

        //private  IBasketRepository _BasketRepository { get; }
        //private  IGenericRepository<Product> _ProductRepo { get; }
        //private  IGenericRepository<DeliveryMethod> _DeliveryMethodRepo { get; }
        //private  IGenericRepository<Order> _OrderRepo { get; }





        #endregion


        public OrderService(IBasketRepository basketRepository,IUnitOfWork unitOfWork)
        {
            _BasketRepository = basketRepository;
            
            _unitOfWork = unitOfWork;//Allow DI for unitofwork
        }

        public IUnitOfWork _unitOfWork { get; }
        private IBasketRepository _BasketRepository { get; }
      
        public async Task<Order?> Create_Order(string BuyerEmail, string BasketId, 
            int DeliveryMethodId, Core.Entities.Order.Address shippingAddress)
        {

            //1. Get Basket using BasketRepo
            var basket = await _BasketRepository.GetBasketAsync(BasketId);//Basket==Cart
            //2. Get items from Basket
            var OrderItems=new List<OrderItem>();
            if (basket?.Items.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                   var product =await _unitOfWork.Repository<Product>().GetAsync(item.Id);
                    //We wanna mapping product item to 
                    var ProductItemOrdered = new ProductItemOrder(product.Id, product.Name, product.PictureUrl);
                    var orderItem = new OrderItem(ProductItemOrdered,item.Price/*We could use product.Price */, item.Quantity);
                     OrderItems.Add(orderItem);
                }
            }


            //3. Calculate SubTotal
            var SubTotal= OrderItems.Sum(OI=>OI.Price*OI.Quantity);

            //4. Get Deleivery Method from database //Using Id
            //inject object from Generic Repoistory =>IGenericRepository<DeliveryMethod> 
            var deliveryMethod=await _unitOfWork.Repository<DeliveryMethod>().GetAsync(DeliveryMethodId);

            //5. Create Order
            var order=new Order(BuyerEmail,shippingAddress,deliveryMethod,OrderItems,SubTotal);

            //6.Add Order Locally
            // _OrderRepo.Add this method doesn't exists so we will create a one in IGenericRepoistory
            await _unitOfWork.Repository<Order>().AddAsync(order);

            //7. Save Order To Database Remotly
            var result= await _unitOfWork.CompleteAsync();//Save changes
            if (result <= 0) return null;
            return order;
             

        }


        public async Task<IReadOnlyList<Order>?> GetOrdersForSpecificUserAsync(string BuyerEmail)
        {
            var Specs = new OrderSpecification(BuyerEmail);
           var orders=await _unitOfWork.Repository<Order>().GetAllWithSpecAsync(Specs);
            return orders;
        }

        public async Task<Order?> GetOrderByIDForSpecificUserAsync(string BuyerEmail, int OrderId)
        {
         var specs=new OrderSpecification(BuyerEmail, OrderId);
            var order= await _unitOfWork.Repository<Order>().GetWithSpecAsync(specs);
            if (order is null) return null;
            return order;
        }
    }
}
