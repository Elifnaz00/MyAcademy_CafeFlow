namespace CafeFlow.Dto.CartDtos
{
    public class CartDto
    {
        public int OrderType { get; set; } = 2;

        public int? TableId { get; set; }

        public int? TableNumber { get; set; }

        public List<CartItemDto> Items { get; set; }
            = new();

        public int TotalItemCount { get; set; }

        public decimal SubTotal { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal TotalPrice { get; set; }
    }
}