using CafeFlow.Entities.Concrete;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface IProductRepository
        : IGenericRepository<Product>
    {
        Task<List<Product>> GetMenuProductsAsync(
            int? categoryId = null,
            string? searchTerm = null);

        Task<List<Product>> GetPopularProductsAsync(
            int count = 6);

        Task<List<Product>> GetFeaturedProductsAsync(
            int count = 4);

        Task<Product?> GetProductWithDetailsAsync(int id);
    }
}