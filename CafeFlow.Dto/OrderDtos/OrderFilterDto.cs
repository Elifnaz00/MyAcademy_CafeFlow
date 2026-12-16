namespace CafeFlow.Dto.OrderDtos
{
    public class OrderFilterDto
    {
        public string? SearchTerm { get; set; }

        public int? OrderType { get; set; }

        public int? OrderStatus { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}