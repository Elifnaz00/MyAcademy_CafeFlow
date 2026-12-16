namespace CafeFlow.Dto.OrderDtos
{
    public class OrderCreatedResultDto
    {
        public int OrderId { get; set; }

        public string OrderNumber { get; set; } = null!;

        public int OrderType { get; set; }

        public int OrderStatus { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime OrderDate { get; set; }
    }
}