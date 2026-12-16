namespace CafeFlow.Dto.OrderDtos
{
    public class OrderStatusHistoryDto
    {
        public int Id { get; set; }

        public int? OldStatus { get; set; }

        public string? OldStatusName { get; set; }

        public int NewStatus { get; set; }

        public string NewStatusName { get; set; } = null!;

        public string? Description { get; set; }

        public string? ChangedByUserName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}