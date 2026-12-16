namespace CafeFlow.Dto.OrderDtos
{
    public class OrderListDto
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; } = null!;

        public string? CustomerName { get; set; }

        public int OrderType { get; set; }

        public string OrderTypeName { get; set; } = null!;

        public int OrderStatus { get; set; }

        public string OrderStatusName { get; set; } = null!;

        public DateTime OrderDate { get; set; }

        public decimal TotalPrice { get; set; }

        public int? TableNumber { get; set; }
    }
}