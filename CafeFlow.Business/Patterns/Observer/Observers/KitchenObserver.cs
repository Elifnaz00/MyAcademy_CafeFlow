using CafeFlow.Business.Patterns.Observer.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Observer.Observers
{
    public class KitchenObserver : IOrderObserver
    {
        private readonly INotificationRepository
            _notificationRepository;

        public KitchenObserver(
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task UpdateAsync(Order order)
        {
            var notification = new Notification
            {
                OrderId = order.Id,
                NotificationType = NotificationType.Kitchen,
                Title = "Yeni Sipariş",
                Message = $"{order.OrderNumber} numaralı sipariş hazırlanmaya hazır.",
                IsRead = false
            };

            await _notificationRepository.AddAsync(notification);
        }
    }
}
