namespace CafeFlow.Dto.NotificationDtos
{
    public class NotificationDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string OrderNumber { get; set; } = null!;

        public int NotificationType { get; set; }

        public string NotificationTypeName { get; set; }
            = null!;

        public string Title { get; set; } = null!;

        public string Message { get; set; } = null!;

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReadAt { get; set; }
    }
}