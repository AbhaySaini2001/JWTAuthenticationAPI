using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthenticationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult GetPublicProducts()
        {
            return Ok(new
            {
                message = "This is public data - no authentication required",
                products = new[]
                {
                    new { id = 1, name = "Product A", price = 100 },
                    new { id = 2, name = "Product B", price = 200 }
                }
            });
        }

        [Authorize]
        [HttpGet("protected")]
        public IActionResult GetProtectedProducts()
        {
            var username = User.Identity?.Name;
            var userId = User.FindFirst("userId")?.Value;
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            return Ok(new
            {
                message = "This is protected data - authentication required",
                authenticatedUser = username,
                userId = userId,
                role = role,
                products = new[]
                {
                    new { id = 1, name = "Premium Product A", price = 1000 },
                    new { id = 2, name = "Premium Product B", price = 2000 },
                    new { id = 3, name = "Premium Product C", price = 3000 }
                }
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult GetAdminProducts()
        {
            return Ok(new
            {
                message = "This is admin-only data",
                products = new[]
                {
                    new { id = 1, name = "Admin Product A", price = 5000, cost = 2500 },
                    new { id = 2, name = "Admin Product B", price = 7000, cost = 3500 }
                }
            });
        }

        [Authorize]
        [HttpPost]
        public IActionResult CreateProduct([FromBody] CreateProductRequest request)
        {
            var username = User.Identity?.Name;

            return Ok(new
            {
                message = "Product created successfully",
                product = new
                {
                    id = new Random().Next(100, 999),
                    name = request.Name,
                    price = request.Price,
                    createdBy = username,
                    createdAt = DateTime.UtcNow
                }
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            return Ok(new { message = $"Product {id} deleted successfully" });
        }
    }

    public class CreateProductRequest
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
