using ecom_api.Common;
using ecom_api.Data;
using ecom_api.Entities;
using ecom_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace ecom_api.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<IEnumerable<Product>>> GetAllAsync()
        {
            var products = await _context.Products.ToListAsync();
            return ApiResponse<IEnumerable<Product>>.Ok(products);
        }

        public async Task<ApiResponse<Product>> AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return ApiResponse<Product>.Ok(product, "Product added successfully", HttpStatusCode.Created);
        }
    }
}
