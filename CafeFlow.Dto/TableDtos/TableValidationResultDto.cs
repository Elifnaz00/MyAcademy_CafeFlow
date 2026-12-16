namespace CafeFlow.Dto.TableDtos
{
    public class TableValidationResultDto
    {
        public bool IsValid { get; set; }

        public string? Message { get; set; }

        public int? TableId { get; set; }

        public int? TableNumber { get; set; }
    }
}