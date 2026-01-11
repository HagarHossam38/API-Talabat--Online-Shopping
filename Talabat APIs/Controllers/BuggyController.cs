using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Repository.Data;
using Talabat_APIs.Errors;

namespace Talabat_APIs.Controllers
{
    //Will inherit it from BaseAPIController
    //[Route("api/[controller]")] //To access any api controller write api/controllername
    //[ApiController]
    public class BuggyController : BaseAPIController
    {
        public StoreDbContext _context { get; }
        public BuggyController(StoreDbContext context)
        {
            _context = context;
        }


        //There's 5 error in api so we will create an endpoint foreach one 


        [HttpGet("notfound")] // To access this endpoind=>GET:  baseurl/api/buggy/notfound
        public ActionResult GetNotFoundRequest()
        {
            var product=_context.products.Find(1000);//search by PK
            if (product is null)
            {
                // return NotFound();


                // return NotFound(new { Message="Not Found", Code=404});//Anonymous Type
                //but we need to use this type in many other fn
                //so we will create error folder in presentaion layer (API) that represent
                //how error will appears in front end => inside it create APiRespinse class
                return NotFound(new ApiResponse(404));//message was null
                //get message value by using GetDefaultMessageForStatusCode method
            }
            return Ok(product);
        }






        //-----------------------------------------------------------------------------------
        //                           Server Error

        [HttpGet("servererror")] // To access this endpoind=>GET:  baseurl/api/buggy/servererror
        public ActionResult GetServerErrorRequest()
        {
            var product = _context.products.Find(1000);//search by PK=> There no product with PK==1000
            //Product==null
            var result=product.ToString();// when we trying to convert null object to string will produce an server error
              //Throw Exception[Null Reference Exception]=>result
              //Runtime error

            return Ok(result);
        }






        //-----------------------------------------------------------------------------------

        [HttpGet("badrequest")]// To access this endpoind=>GET:  baseurl/api/buggy/badrequest
        public ActionResult GetBadRequest() {
           return BadRequest(new ApiResponse(400));

        }




        //-----------------------------------------------------------------------------------
        //                           Validation Error

        [HttpGet("badrequest/{id}")]// To access this endpoind=>GET:  baseurl/api/buggy/badrequest
        // to differentiate between 2 bad requst endpint=> using different route templates.
        // the second has id
        public ActionResult GetBadRequest(int? id) //Validation Error
        {//if we send id as string not int
            //endpoint will not callsed
            //handle it in program.cs
            return Ok(new ApiValidationErrorResponse());

        }



//-----------------------------------------------------------------------------------
        [HttpGet("unauthorized")]// To access this endpoind=>GET:  baseurl/api/buggy/unauthorized
        public ActionResult GetUnAuthorizedError() {
            return Unauthorized(new ApiResponse(401));
        }
    }
}
