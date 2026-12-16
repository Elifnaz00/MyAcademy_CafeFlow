using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class ProductOptionRepository
        : GenericRepository<ProductOption>,
          IProductOptionRepository
    {
        public ProductOptionRepository(CafeFlowContext context)
            : base(context)
        {
        }

        public async Task<List<ProductOption>>
            GetActiveOptionsByProductIdAsync(int productId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.ProductId == productId &&
                            x.IsActive)
                .OrderBy(x => x.OptionType)
                .ThenBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<ProductOption>> GetValidOptionsAsync(
            int productId,
            IEnumerable<int> optionIds)
        {
            var ids = optionIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<ProductOption>();
            }

            return await _dbSet
                .AsNoTracking()
                .Where(x => x.ProductId == productId &&
                            x.IsActive &&
                            ids.Contains(x.Id))
                .ToListAsync();
        }
    }
}