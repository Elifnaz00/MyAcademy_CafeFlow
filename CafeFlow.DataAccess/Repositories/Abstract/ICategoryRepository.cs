using CafeFlow.Entities.Concrete;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface ICategoryRepository
        : IGenericRepository<Category>
    {
        Task<List<Category>> GetActiveCategoriesAsync();

        Task<List<Category>> GetCategoriesWithProductsAsync();
    }
}