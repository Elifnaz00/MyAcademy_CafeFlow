using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class CategoryRepository
        : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(CafeFlowContext context)
            : base(context)
        {
        }

        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesWithProductsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.Products)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
        }
    }
}