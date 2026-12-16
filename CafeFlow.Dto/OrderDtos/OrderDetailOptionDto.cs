namespace CafeFlow.Dto.OrderDtos
{
    public class OrderDetailOptionDto
    {
        public int Id { get; set; }

        public string OptionName { get; set; } = null!;

        public int OptionType { get; set; }

        public string OptionTypeName { get; set; } = null!;

        public decimal AdditionalPrice { get; set; }
    }
}