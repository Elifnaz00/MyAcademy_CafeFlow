namespace CafeFlow.Dto.CategoryDtos
{
    public class CategoryMenuDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public string? Icon { get; set; }
    }
}