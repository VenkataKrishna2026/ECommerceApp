using Application.DTOs;
using Application.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{

  private readonly IProductService _productService;
  private readonly ILogger<ProductsController> _logger;
    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }
    [HttpGet("All")]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProductsAsync()
    {
        try
        {
            _logger.LogInformation("Fetching all products.");
            var products = await _productService.GetProductsAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching the products.");
            return StatusCode(500, "Internal server error");
        }
    
    }
    [HttpGet("ById/{id}")]
    public async Task<ActionResult<ProductResponseDto>> GetProductByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation($"Fetching product with ID: {id}");
            var product = await _productService.GetProductByIdAsync(id);
            if (product is null)
            {
                _logger.LogWarning($"Product with ID: {id} not found.");
                return NotFound();
            }
            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An error occurred while fetching the product with ID: {id}");
            return StatusCode(500, "Internal server error");
        }   
  
    }
    [HttpPost("Create")]
    public async Task<ActionResult<ProductResponseDto>> CreateProductAsync(ProductRequestDto productDto)
    {
        try
        {
            _logger.LogInformation("Creating a new product.");
            var createdProduct = await _productService.CreateProductAsync(productDto);
            return CreatedAtAction(nameof(GetProductByIdAsync), new { id = createdProduct.Id }, createdProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating the product.");
            return StatusCode(500, "Internal server error");
        }
    } 
    [HttpPut("Update/{id}")]
    public async Task<ActionResult<ProductResponseDto>> UpdateProductAsync(int id, ProductRequestDto productDto)
    {
        try
        {
            _logger.LogInformation($"Updating product with ID: {id}");
            var updatedProduct = await _productService.UpdateProductAsync(id, productDto);
            if (updatedProduct is null)
            {
                _logger.LogWarning($"Product with ID: {id} not found.");
                return NotFound();
            }
            return Ok(updatedProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An error occurred while updating the product with ID: {id}");
            return StatusCode(500, "Internal server error");
        }
    }
    [HttpDelete("Delete/{id}")]
    public async Task<ActionResult> DeleteProductAsync(int id)
    {
        try
        {
            _logger.LogInformation($"Deleting product with ID: {id}");
            var result = await _productService.DeleteProductAsync(id);
            if (!result)
            {
                _logger.LogWarning($"Product with ID: {id} not found.");
                return NotFound();
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An error occurred while deleting the product with ID: {id}");
            return StatusCode(500, "Internal server error");
        }
    }
}
