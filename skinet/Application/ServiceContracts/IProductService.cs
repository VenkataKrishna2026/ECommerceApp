using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Core.Entities;

namespace Application.ServiceContracts
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto?>> GetProductsAsync();
        Task<ProductResponseDto?> GetProductByIdAsync(int id);
        Task<ProductResponseDto> CreateProductAsync(ProductRequestDto createProductDto);
        Task<ProductResponseDto?> UpdateProductAsync(int id, ProductRequestDto updateProductDto);
        Task<bool> DeleteProductAsync(int Id);
    }
}