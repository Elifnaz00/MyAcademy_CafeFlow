namespace CafeFlow.Dto.CartDtos
{
    public class AddToCartDto
    {
        public int ProductId { get; set; }

        public int ProductSizeId { get; set; }

        public int Quantity { get; set; } = 1;

        public List<int> ProductOptionIds { get; set; }
            = new();

        public string? Note { get; set; }
    }
}