using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class OrderStatusHistoryRepository
        : GenericRepository<OrderStatusHistory>,
          IOrderStatusHistoryRepository
    {
        public OrderStatusHistoryRepository(
            CafeFlowContext context) : base(context)
        {
        }

        public async Task<List<OrderStatusHistory>>
            GetByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.ChangedByUser)
                .Where(x => x.OrderId == orderId)
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<OrderStatusHistory?>
            GetLatestStatusAsync(int orderId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.OrderId == orderId)
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }
    }
}