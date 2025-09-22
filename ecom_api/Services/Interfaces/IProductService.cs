using ecom_api.Common;
using ecom_api.Entities;

namespace ecom_api.Services.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<IEnumerable<Product>>> GetAllAsync();
        Task<ApiResponse<Product>> AddAsync(Product product);
    }
}
