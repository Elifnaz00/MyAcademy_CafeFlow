using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface IOrderRepository
        : IGenericRepository<Order>
    {
        Task<Order?> GetOrderWithDetailsAsync(int orderId);

        Task<List<Order>> GetOrdersAsync(
            OrderStatus? status = null,
            OrderType? orderType = null);

        Task<List<Order>> GetOrdersByCustomerIdAsync(
            int customerId);

        Task<bool> OrderNumberExistsAsync(
            string orderNumber);
    }
}