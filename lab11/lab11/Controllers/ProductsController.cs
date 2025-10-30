using Microsoft.AspNetCore.Mvc;
using lab11.Models;
using lab11.Services;

namespace lab11.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    // GET: api/products
    [HttpGet]
    public IActionResult GetAllProducts()
    {
        var products = _productService.GetAllProducts();
        return Ok(products);
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        var product = _productService.GetProductById(id);

        if (product == null)
        {
            return NotFound(new { message = $"Продукт с ID {id} не найден" });
        }

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public IActionResult CreateProduct(Product product)
    {
        if (product == null)
        {
            return BadRequest(new { message = "Данные продукта не могут быть пустыми" });
        }

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest(new { message = "Название продукта обязательно" });
        }

        if (product.Price < 0)
        {
            return BadRequest(new { message = "Цена не может быть отрицательной" });
        }

        var createdProduct = _productService.AddProduct(product);
        return CreatedAtAction(nameof(GetProduct), new { id = createdProduct.Id }, createdProduct);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, Product product)
    {
        if (product == null)
        {
            return BadRequest(new { message = "Данные продукта не могут быть пустыми" });
        }

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest(new { message = "Название продукта обязательно" });
        }

        if (product.Price < 0)
        {
            return BadRequest(new { message = "Цена не может быть отрицательной" });
        }

        var success = _productService.UpdateProduct(id, product);

        if (!success)
        {
            return NotFound(new { message = $"Продукт с ID {id} не найден" });
        }

        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        var success = _productService.DeleteProduct(id);

        if (!success)
        {
            return NotFound(new { message = $"Продукт с ID {id} не найден" });
        }

        return NoContent();
    }
}