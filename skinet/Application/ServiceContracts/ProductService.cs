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

        public async Task<ProductResponseDto> CreateProductAsync(ProductRequestDto createProductDto)
        {
            var product = createProductDto.ToProduct();
            var createdProduct = await _productRepository.CreateProductAsync(product);
            return createdProduct.ToProductResponseDto();
        }

        public async Task<bool> DeleteProductAsync(int Id)
        {
            var product = await _productRepository.DeleteProductAsync(Id);
            if (product is false)
            {
                return false;
            }              
            return true;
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

        public async Task<ProductResponseDto?> UpdateProductAsync(int id, ProductRequestDto updateProductDto)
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
       
    }
}