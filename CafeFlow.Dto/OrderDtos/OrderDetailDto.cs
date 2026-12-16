using CafeFlow.Dto.CustomerDtos;

namespace CafeFlow.Dto.OrderDtos
{
    public class OrderDetailDto
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; } = null!;

        public int OrderType { get; set; }

        public string OrderTypeName { get; set; } = null!;

        public int OrderStatus { get; set; }

        public string OrderStatusName { get; set; } = null!;

        public DateTime OrderDate { get; set; }

        public CustomerDto? Customer { get; set; }

        public string? DeliveryAddress { get; set; }

        public DateTime? PickupTime { get; set; }

        public int? TableNumber { get; set; }

        public string? Note { get; set; }

        public decimal SubTotal { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal TotalPrice { get; set; }

        public List<OrderItemDto> Items { get; set; }
            = new();

        public List<OrderStatusHistoryDto> StatusHistories
        { get; set; } = new();

        public List<int> AllowedNextStatuses { get; set; }
            = new();
    }
}