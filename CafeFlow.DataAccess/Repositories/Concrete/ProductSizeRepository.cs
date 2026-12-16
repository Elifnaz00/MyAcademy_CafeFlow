using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class ProductSizeRepository
        : GenericRepository<ProductSize>, IProductSizeRepository
    {
        public ProductSizeRepository(CafeFlowContext context)
            : base(context)
        {
        }

        public async Task<List<ProductSize>>
            GetActiveSizesByProductIdAsync(int productId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.ProductId == productId &&
                            x.IsActive)
                .OrderBy(x => x.SizeType)
                .ToListAsync();
        }

        public async Task<ProductSize?> GetDefaultSizeAsync(
            int productId)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.ProductId == productId &&
                    x.IsDefault &&
                    x.IsActive);
        }

        public async Task<ProductSize?> GetValidSizeAsync(
            int productId,
            int sizeId)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == sizeId &&
                    x.ProductId == productId &&
                    x.IsActive);
        }
    }
}