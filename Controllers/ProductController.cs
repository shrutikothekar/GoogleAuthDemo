using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoogleAuthDemo.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : Controller
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            try
            {
                return Ok("Secure Data - Only with JWT");
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }
    }
}
