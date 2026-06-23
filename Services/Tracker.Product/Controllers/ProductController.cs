using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Tracker.Product.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("getProduct")]
        public IActionResult GetProduct()
        {
            // Logic to retrieve product by id
            return Ok(new { Id = 1, Name = "Sample Product" });
        }
    }
}
