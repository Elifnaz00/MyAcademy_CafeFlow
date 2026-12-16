namespace CafeFlow.Dto.ProductDtos
{
    public class ProductListDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public decimal BasePrice { get; set; }

        public decimal StartingPrice { get; set; }

        public decimal DefaultSizePrice { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;

        public bool IsFeatured { get; set; }

        public bool IsPopular { get; set; }

        public bool IsAvailable { get; set; }
    }
}