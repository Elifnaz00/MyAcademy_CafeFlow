using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class ProductRepository
        : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(CafeFlowContext context)
            : base(context)
        {
        }

        public async Task<List<Product>> GetMenuProductsAsync(
            int? categoryId = null,
            string? searchTerm = null)
        {
            IQueryable<Product> query = _dbSet
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.ProductSizes
                    .Where(s => s.IsActive))
                .Where(x => x.IsActive &&
                            x.IsAvailable &&
                            x.Category.IsActive);

            if (categoryId.HasValue)
            {
                query = query.Where(x =>
                    x.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(x =>
                    x.Name.Contains(searchTerm) ||
                    x.Description.Contains(searchTerm));
            }

            return await query
                .OrderBy(x => x.Category.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<Product>> GetPopularProductsAsync(
            int count = 6)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.ProductSizes
                    .Where(s => s.IsActive))
                .Where(x => x.IsActive &&
                            x.IsAvailable &&
                            x.IsPopular &&
                            x.Category.IsActive)
                .OrderBy(x => x.Id)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Product>> GetFeaturedProductsAsync(
            int count = 4)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.ProductSizes
                    .Where(s => s.IsActive))
                .Where(x => x.IsActive &&
                            x.IsAvailable &&
                            x.IsFeatured &&
                            x.Category.IsActive)
                .OrderBy(x => x.Id)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Product?> GetProductWithDetailsAsync(
            int id)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.ProductSizes
                    .Where(s => s.IsActive))
                .Include(x => x.ProductOptions
                    .Where(o => o.IsActive))
                .AsSplitQuery()
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.IsActive &&
                    x.IsAvailable &&
                    x.Category.IsActive);
        }
    }
}