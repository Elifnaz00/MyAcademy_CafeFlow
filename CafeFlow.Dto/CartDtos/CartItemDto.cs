namespace CafeFlow.Dto.CartDtos
{
    public class CartItemDto
    {
        public Guid CartItemId { get; set; }
            = Guid.NewGuid();

        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public int ProductSizeId { get; set; }

        public int SizeType { get; set; }

        public string SizeName { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal BasePrice { get; set; }

        public decimal SizeAdditionalPrice { get; set; }

        public decimal OptionsTotalPrice { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal { get; set; }

        public string? Note { get; set; }

        public List<CartItemOptionDto> Options { get; set; }
            = new();
    }
}