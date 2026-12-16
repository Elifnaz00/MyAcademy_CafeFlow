using CafeFlow.Entities.Concrete;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface IProductOptionRepository
        : IGenericRepository<ProductOption>
    {
        Task<List<ProductOption>> GetActiveOptionsByProductIdAsync(
            int productId);

        Task<List<ProductOption>> GetValidOptionsAsync(
            int productId,
            IEnumerable<int> optionIds);
    }
}