using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface INotificationRepository
        : IGenericRepository<Notification>
    {
        Task<List<Notification>> GetNotificationsAsync(
            NotificationType? notificationType = null,
            bool? isRead = null);

        Task<List<Notification>> GetByOrderIdAsync(
            int orderId);

        Task<int> GetUnreadCountAsync(
            NotificationType? notificationType = null);
    }
}