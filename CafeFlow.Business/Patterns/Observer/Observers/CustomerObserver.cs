using CafeFlow.Business.Patterns.Observer.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.Observer.Observers
{
    public class CustomerObserver : IOrderObserver
    {
        private readonly INotificationRepository
            _notificationRepository;

        public CustomerObserver(
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task UpdateAsync(Order order)
        {
            var notification = new Notification
            {
                OrderId = order.Id,
                NotificationType = NotificationType.Customer,
                Title = "Siparişiniz Alındı",
                Message = $"{order.OrderNumber} numaralı " +
                          "siparişiniz başarıyla oluşturuldu.",
                IsRead = false
            };

            await _notificationRepository.AddAsync(notification);
        }
    }
}