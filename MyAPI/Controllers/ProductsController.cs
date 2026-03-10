using Microsoft.AspNetCore.Mvc;
using MyAPI.Models;

namespace MyAPI.Controllers
{
    // This controller demonstrates building up a REST API for products
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // In-memory data store for demonstration (in real apps, use a database)
        static List<Product> products = new()
        {
            new Product() { Id = 1, Name = "Laptop", Price = 20000.00m},
            new Product() { Id = 2, Name = "Screen", Price = 1500.00m}
        };

        // Initial approach: Direct return (commented out to show evolution)
        // This works and shows what ASP.NET does completely by itself
        // public List<Product> GetAll()
        // {
        //     return products;
        // }

        // Improved: Use ActionResult and helper methods
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(products); // Returns 200 OK with data
        }

        // GET by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // POST
        [HttpPost]
        public IActionResult Add(Product product)
        {
            var existing = products.FirstOrDefault(p => p.Id == product.Id);

            if (existing is not null)
            {
                // Evolution of error handling:
                // Initially might try BadRequest with string message
                // return BadRequest($"A product with id {product.Id} already exists.");
                // Or with anonymous object for JSON
                // return BadRequest(new { message = $"A product with id {product.Id} already exists."});
                // But Problem() provides structured error response per RFC 7807
                return Problem(
                    title: "Product already exists",
                    detail: $"A product with id {product.Id} already exists.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            products.Add(product);

            // Return 201 Created with Location header pointing to new resource
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // PUT: Update existing resource
        [HttpPut("{id}")]
        public IActionResult Update(int id, Product updatedProduct)
        {

            if (id != updatedProduct.Id)
            {
                return Problem(
                    title: "Invalid product id",
                    detail: "The id in the URL must match the id in the request body.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var existing = products.FirstOrDefault(p => p.Id == id);

            if (existing is null)
            {
                return NotFound();
            }

            // Update the product properties
            existing.Name = updatedProduct.Name;
            existing.Price = updatedProduct.Price;

            return NoContent(); // Successful update with no response body
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                return NotFound();
            }

            products.Remove(product);

            return NoContent();
        }
    }
}
