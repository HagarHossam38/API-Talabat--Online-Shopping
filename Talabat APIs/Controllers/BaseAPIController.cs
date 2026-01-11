using Microsoft.AspNetCore.Mvc;

namespace Talabat_APIs.Controllers
{
    [Route("api/[controller]")] //must added to define that is in api controller
    [ApiController]
    public class BaseAPIController:ControllerBase
    {
    }
}
