using CafeFlow.Entities.Concrete;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface IProductSizeRepository
        : IGenericRepository<ProductSize>
    {
        Task<List<ProductSize>> GetActiveSizesByProductIdAsync(
            int productId);

        Task<ProductSize?> GetDefaultSizeAsync(
            int productId);

        Task<ProductSize?> GetValidSizeAsync(
            int productId,
            int sizeId);
    }
}