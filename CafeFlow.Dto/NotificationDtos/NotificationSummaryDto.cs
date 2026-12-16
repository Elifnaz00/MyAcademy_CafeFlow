namespace CafeFlow.Dto.NotificationDtos
{
    public class NotificationSummaryDto
    {
        public int TotalUnreadCount { get; set; }

        public int KitchenUnreadCount { get; set; }

        public int CashierUnreadCount { get; set; }

        public int CustomerUnreadCount { get; set; }
    }
}