using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Core.Entities;

namespace Application.Mappers
{
    public static class ProductMapper
    {
        public static ProductResponseDto ToProductResponseDto(this Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                PictureUrl = product.PictureUrl,
                ProductType = product.Type,
                ProductBrand = product.Brand,
                QuantityInStock = product.QuantityInStock   
            };
        }
        public static Product ToProduct(this ProductRequestDto createProductDto)
        {
            return new Product
            {
                Name = createProductDto.Name,
                Description = createProductDto.Description,
                Price = createProductDto.Price,
                PictureUrl = createProductDto.PictureUrl,
                Type = createProductDto.ProductType,
                Brand = createProductDto.ProductBrand,
                QuantityInStock = createProductDto.QuantityInStock
            };
        }        
        
    }
}