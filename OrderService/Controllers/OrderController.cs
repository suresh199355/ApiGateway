using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class OrderController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public IActionResult GetAction()
        {
            return Ok(new[]
       {
            new { Id = 1, Product="Laptop", Price=90000 },
            new { Id = 2, Product="Phone", Price=40000 }
        });
        }
    }
}
