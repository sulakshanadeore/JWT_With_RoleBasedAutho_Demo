using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_With_RoleBasedAutho_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("public")]
        [AllowAnonymous]
        public IActionResult Get() {
            return Ok("this is a public method");
        
        }

        [Authorize]
        [HttpGet("user")]
        public IActionResult GetUser() {
            return Ok($"Hello , {User.Identity.Name}, You are allowed to access this method");
        
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult GetAdmin() {
            return Ok($"HEllo Admin, this is only for you");
        
        }



    }
}
