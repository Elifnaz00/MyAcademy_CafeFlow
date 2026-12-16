using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class NotificationRepository
        : GenericRepository<Notification>,
          INotificationRepository
    {
        public NotificationRepository(
            CafeFlowContext context) : base(context)
        {
        }

        public async Task<List<Notification>>
            GetNotificationsAsync(
                NotificationType? notificationType = null,
                bool? isRead = null)
        {
            IQueryable<Notification> query = _dbSet
                .AsNoTracking()
                .Include(x => x.Order);

            if (notificationType.HasValue)
            {
                query = query.Where(x =>
                    x.NotificationType == notificationType.Value);
            }

            if (isRead.HasValue)
            {
                query = query.Where(x =>
                    x.IsRead == isRead.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<List<Notification>>
            GetByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.OrderId == orderId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(
            NotificationType? notificationType = null)
        {
            IQueryable<Notification> query = _dbSet
                .Where(x => !x.IsRead);

            if (notificationType.HasValue)
            {
                query = query.Where(x =>
                    x.NotificationType == notificationType.Value);
            }

            return await query.CountAsync();
        }
    }
}