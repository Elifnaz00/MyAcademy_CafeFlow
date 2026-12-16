namespace CafeFlow.Dto.OrderDtos
{
    public class OrderItemDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public int SizeType { get; set; }

        public string SizeName { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal BasePrice { get; set; }

        public decimal SizeAdditionalPrice { get; set; }

        public decimal OptionsTotalPrice { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal { get; set; }

        public string? Note { get; set; }

        public List<OrderDetailOptionDto> Options { get; set; }
            = new();
    }
}