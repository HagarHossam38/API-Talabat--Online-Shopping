using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;
using Talabat.Core;
using Talabat.Core.Entities.Order;
using Talabat.Core.Services.Interfaces;
using Talabat.Service;
using Talabat_APIs.DTOs;
using Talabat_APIs.Errors;

namespace Talabat_APIs.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class OrdersController : BaseAPIController
    {

        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public OrdersController(IOrderService orderService, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _orderService = orderService; //Allow DI
            _mapper = mapper;
          _unitOfWork = unitOfWork;
        }

        [HttpPost]//Post: BaseUrl/api/Orders
        [Authorize]
        public async Task<ActionResult<Order>> CreateOrder(OrderDto model)
        {
            //We will create a Dto
            //we need createOrder method that exist in OrderServices Class = inject object
            var BuyerEmail = User.FindFirstValue(ClaimTypes.Email);

            //Model Shipping Address type is=>  AddressDto while the fn wait for Address type object
            //So we will use automapper to convert it
            var shippingAddress = _mapper.Map<AddressDto, Address>(model.ShippingAddress);
            var order=await _orderService.Create_Order(BuyerEmail, model.BasketId, model.DeliveryMethodId, shippingAddress);
            if (order is null) 
                return BadRequest(new ApiResponse(400, "There is a problem with your order"));
                    
            return Ok(order);
        }

        [HttpGet] //BaseUrl/api/Orders
        [Authorize] 
        public async Task<ActionResult<IReadOnlyList<Order>>> GetOrdersForUser()
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var orders = await _orderService.GetOrdersForSpecificUserAsync(buyerEmail);
            if (orders is null)
                return NotFound(new ApiResponse(404, "There's no order for you "));
            return Ok(orders);
        }



        [HttpGet("{id}")] //BaseUrl/api/Orders/5
        [Authorize]
        public async Task<ActionResult<Order>> GetOrderForUser(int id)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var order = await _orderService.GetOrderByIDForSpecificUserAsync(buyerEmail,id);
            if (order is null)
                return NotFound(new ApiResponse(404, $"There's no order with id: {id} for you "));
            return Ok(order);
        }

        [HttpGet("DeliveryMethods")] //BaseUrl/api/Orders/DeliveryMethod
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetAllDeliveryMethods()
        {
            var Methods= await _unitOfWork.Repository<DeliveryMethod>().GetAllAsync();
           
            return Ok(Methods);
        }
        
    }


}
