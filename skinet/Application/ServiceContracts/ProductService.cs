using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Mappers;
using Core.Entities;
using Core.RepositoryContracts;
using Microsoft.Extensions.Logging;

namespace Application.ServiceContracts
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;
        public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<ProductResponseDto> CreateProductAsync(ProductRequestDto createProductDto)
        {
            try
            {
                var product = createProductDto.ToProduct();
                var createdProduct = await _productRepository.CreateProductAsync(product);
                return createdProduct.ToProductResponseDto();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the product.");
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(int Id)
        {
            try
            {
                var product = await _productRepository.DeleteProductAsync(Id);
                if (product is false)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the product.");
                throw;
            }   
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(id);
                if(product is not null)
                {
                    return product.ToProductResponseDto();
                }
                return new ProductResponseDto();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching the product.");
                throw;
            }
        }       
        

        public async Task<IEnumerable<ProductResponseDto?>> GetProductsAsync()
        {
            try
            {
                var products = await _productRepository.GetProductsAsync();
                return products.Select(p => p?.ToProductResponseDto()).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching the products.");
                throw;
            }              
        }

        public async Task<ProductResponseDto?> UpdateProductAsync(int id, ProductRequestDto updateProductDto)
        {
            try
            {
                var product = updateProductDto.ToProduct();
                product.Id = id;
                var updatedProduct = await _productRepository.UpdateProductAsync(product);            
                if(updatedProduct is not null)
                {
                    return updatedProduct?.ToProductResponseDto();
                }
                return new ProductResponseDto();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the product.");
                throw;
            }
        }

    }
}