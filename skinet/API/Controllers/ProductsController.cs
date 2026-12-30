using Application.DTOs;
using Application.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{

  private readonly IProductService _productService;
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }
    [HttpGet("All")]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProductsAsync()
    {
        var products = await _productService.GetProductsAsync();
        return Ok(products);
    }
    [HttpGet("ById/{id}")]
    public async Task<ActionResult<ProductResponseDto>> GetProductByIdAsync(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if(product is null)
        {
            return NotFound();
        }
        return Ok(product);
    }
    [HttpPost("Create")]
    public async Task<ActionResult<ProductResponseDto>> CreateProductAsync(ProductResponseDto productDto)
    {
        // Assuming you have a method in your service to create a product
        var createdProduct = await _productService.CreateProductAsync(productDto);
        return CreatedAtAction(nameof(GetProductByIdAsync), new { id = createdProduct.Id }, createdProduct);
    } 
}