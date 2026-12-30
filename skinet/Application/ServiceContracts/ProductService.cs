using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Mappers;
using Core.Entities;
using Core.RepositoryContracts;

namespace Application.ServiceContracts
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            var product = createProductDto.ToProduct();
            var createdProduct = await _productRepository.CreateProductAsync(product);
            return createdProduct.ToProductResponseDto();
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            if(product is not null)
            {
                return product.ToProductResponseDto();
            }
            return new ProductResponseDto();
        }

        public async Task<IEnumerable<ProductResponseDto?>> GetProductsAsync()
        {
            var products = await _productRepository.GetProductsAsync();
            return products.Select(p => p?.ToProductResponseDto()).ToList();
        }
    }
}