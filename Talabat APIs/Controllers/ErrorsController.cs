using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat_APIs.Errors;

namespace Talabat_APIs.Controllers
{
    [Route("errors/{code}")] //error//any status code
    [ApiController]
    [ApiExplorerSettings(IgnoreApi =true)]
    

    public class ErrorsController : ControllerBase
    {//this class will not inherit from BaseAPIController
        //because we wanna change its route


        //No Verb Determined
        public ActionResult Error(int code)//Endpoint
        {
            //Response to return Respone for any not found endpoint
            return NotFound(new ApiResponse( code,"Endpoint is not found"));
        }
    }
}
