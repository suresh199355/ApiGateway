using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public IActionResult GetAction()
        {
            return Ok(new[]
       {
            new { Id = 1, Name="Laptop" },
            new { Id = 2, Name="Phone" }
        });
        }
    }
}
