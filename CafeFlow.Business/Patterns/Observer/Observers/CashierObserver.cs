using CafeFlow.Business.Patterns.Observer.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.Observer.Observers
{
    public class CashierObserver : IOrderObserver
    {
        private readonly INotificationRepository
            _notificationRepository;

        public CashierObserver(
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task UpdateAsync(Order order)
        {
            var notification = new Notification
            {
                OrderId = order.Id,
                NotificationType = NotificationType.Cashier,
                Title = "Yeni Sipariş Kaydı",
                Message = $"{order.OrderNumber} numaralı, " +
                          $"{order.TotalPrice:N2} TL tutarındaki " +
                          "sipariş oluşturuldu.",
                IsRead = false
            };

            await _notificationRepository.AddAsync(notification);
        }
    }
}