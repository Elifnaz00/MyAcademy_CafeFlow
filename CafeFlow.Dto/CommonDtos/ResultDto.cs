namespace CafeFlow.Dto.CommonDtos
{
    public class ResultDto
    {
        public bool IsSuccess { get; set; }

        public string? Message { get; set; }

        public List<string> Errors { get; set; }
            = new();
    }
}