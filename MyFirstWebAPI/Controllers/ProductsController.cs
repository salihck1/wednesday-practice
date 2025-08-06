using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MyFirstWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        // Sample in-memory list
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Apple" },
            new Product { Id = 2, Name = "Banana" },
            new Product { Id = 3, Name = "Cherry" }
        };

        // GET /products
        [HttpGet]
        public ActionResult<IEnumerable<Product>> Get()
        {
            return Ok(products);
        }

        // GET /products/{id}
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST /products
        [HttpPost]
        public ActionResult<Product> Create(Product newProduct)
        {
            // Generate new ID
            int newId = products.Any() ? products.Max(p => p.Id) + 1 : 1;
            newProduct.Id = newId;
            products.Add(newProduct);
            return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
        }

        // PUT /products/{id}
        [HttpPut("{id}")]
        public ActionResult Update(int id, Product updatedProduct)
        {
            var existing = products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return NotFound();

            existing.Name = updatedProduct.Name;
            return NoContent(); // 204 success with no return
        }

        // DELETE /products/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            products.Remove(product);
            return NoContent();
        }
    }

    // Product class inside the same file
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
