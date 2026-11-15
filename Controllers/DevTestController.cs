
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/dev-test")]
    [Authorize(Roles = "Admin")]
    public class DevTestController : ControllerBase
    {
        [HttpGet("exception")]
        public IActionResult ThrowException()
        {
            throw new Exception("Testing global exception handling.");
        }
    }
}
