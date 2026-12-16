namespace CafeFlow.Dto.ProductOptionDtos
{
    public class ProductOptionGroupDto
    {
        public int OptionType { get; set; }

        public string OptionTypeName { get; set; } = null!;

        public bool AllowMultipleSelection { get; set; }

        public List<ProductOptionDto> Options { get; set; }
            = new();
    }
}