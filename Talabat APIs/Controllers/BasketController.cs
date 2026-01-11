using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.Repositories.Interfaces;
using Talabat_APIs.Errors;

namespace Talabat_APIs.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]

    //Endpoints
    public class BasketController : BaseAPIController
    {
        private readonly IBasketRepository _basketRepository;
        public BasketController(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }


        //  [HttpGet("{id}")] //Get: api/basket/id     =>URL
        [HttpGet] //Get: api/basket?id=4    => QueryParams
        public async Task<ActionResult<CustomerBasket>> GetBasket(string id)
        {
            var basket = await _basketRepository.GetBasketAsync(id);
            return Ok(basket ?? new CustomerBasket(id));
            //if basket is not found create new empty basket
        }


        [HttpPost] //Post:  api/basket
        public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasket basket)
        {
            var createdOrUpdated = await _basketRepository.UpdateBasketAsync(basket);
            if (createdOrUpdated is null) return BadRequest(new ApiResponse(400));
            return Ok(createdOrUpdated);
        }

        [HttpDelete]
        public async Task DeleteBasket(string id)
        {
            await _basketRepository.DeleteBasketAsync(id);

        }

    }
}
