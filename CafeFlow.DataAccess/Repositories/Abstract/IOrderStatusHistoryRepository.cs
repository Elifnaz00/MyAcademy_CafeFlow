using CafeFlow.Entities.Concrete;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface IOrderStatusHistoryRepository
        : IGenericRepository<OrderStatusHistory>
    {
        Task<List<OrderStatusHistory>> GetByOrderIdAsync(
            int orderId);

        Task<OrderStatusHistory?> GetLatestStatusAsync(
            int orderId);
    }
}