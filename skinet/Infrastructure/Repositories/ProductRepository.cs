using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.RepositoryContracts;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly StoreContext _context;
        public ProductRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return await Task.FromResult(product);
        }

        public async Task<bool> DeleteProductAsync(int Id)
        {
            var product = await _context.Products.FindAsync(Id);
            if(product is null)
            {
                return await Task.FromResult(false);
            }
            else
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                return await Task.FromResult(true);
            }
        }        
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<IEnumerable<Product?>> GetProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> UpdateProductAsync(Product product)
        {
            var existingProduct = _context.Products.Find(product.Id);
            if(existingProduct is null)
            {
                return await Task.FromResult<Product?>(null);
            }
            else
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.PictureUrl = product.PictureUrl;
                existingProduct.QuantityInStock = product.QuantityInStock;
               _context.Update(existingProduct);
                _context.SaveChanges();
                return await Task.FromResult<Product?>(existingProduct);
            }
        }
    }
}