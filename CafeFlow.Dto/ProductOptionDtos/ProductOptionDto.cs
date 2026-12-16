namespace CafeFlow.Dto.ProductOptionDtos
{
    public class ProductOptionDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int OptionType { get; set; }

        public string OptionTypeName { get; set; } = null!;

        public decimal AdditionalPrice { get; set; }
    }
}