namespace CafeFlow.Dto.CartDtos
{
    public class CartItemOptionDto
    {
        public int ProductOptionId { get; set; }

        public string OptionName { get; set; } = null!;

        public int OptionType { get; set; }

        public decimal AdditionalPrice { get; set; }
    }
}