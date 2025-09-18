using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetAuth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> Products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 1299.99m },
        new Product { Id = 2, Name = "Headphones", Price = 199.99m },
        new Product { Id = 3, Name = "Keyboard", Price = 89.99m },
    };
    
    [HttpGet]
    [AllowAnonymous]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(Products);
    
    [HttpGet("secure")]
    [Authorize]
    public ActionResult<IEnumerable<Product>> GetSecure() => Ok(Products);
    
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public ActionResult<Product> Create(ProductCreateRequest request)
    {
        var nextId = Products.Any() ? Products.Max(p => p.Id) + 1 : 1;
        var product = new Product { Id = nextId, Name = request.Name, Price = request.Price };
        Products.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }
    
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult Delete(int id)
    {
        var found = Products.FirstOrDefault(p => p.Id == id);
        if (found is null) return NotFound();
        Products.Remove(found);
        return NoContent();
    }
    
    [HttpGet("manage")]
    [Authorize(Roles = "Manager,Admin")]
    public ActionResult<string> Manage()
    {
        return Ok("Accessible by Manager or Admin");
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public ActionResult<Product> GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product is null) return NotFound();
        return Ok(product);
    }
}

public class ProductCreateRequest
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
}