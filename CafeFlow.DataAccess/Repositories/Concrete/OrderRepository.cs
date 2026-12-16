using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class OrderRepository
        : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(CafeFlowContext context)
            : base(context)
        {
        }

        public async Task<Order?> GetOrderWithDetailsAsync(
            int orderId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.Customer)
                .Include(x => x.Table)
                .Include(x => x.OrderDetails)
                    .ThenInclude(x => x.OrderDetailOptions)
                .Include(x => x.OrderStatusHistories)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == orderId);
        }

        public async Task<List<Order>> GetOrdersAsync(
            OrderStatus? status = null,
            OrderType? orderType = null)
        {
            IQueryable<Order> query = _dbSet
                .AsNoTracking()
                .Include(x => x.Customer)
                .Include(x => x.Table);

            if (status.HasValue)
            {
                query = query.Where(x =>
                    x.OrderStatus == status.Value);
            }

            if (orderType.HasValue)
            {
                query = query.Where(x =>
                    x.OrderType == orderType.Value);
            }

            return await query
                .OrderByDescending(x => x.OrderDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<List<Order>>
            GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.CustomerId == customerId)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();
        }

        public async Task<bool> OrderNumberExistsAsync(
            string orderNumber)
        {
            return await _dbSet
                .AnyAsync(x => x.OrderNumber == orderNumber);
        }
    }
}