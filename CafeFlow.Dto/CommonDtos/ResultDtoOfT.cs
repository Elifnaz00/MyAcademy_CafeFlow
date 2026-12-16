namespace CafeFlow.Dto.CommonDtos
{
    public class ResultDto<T> : ResultDto
    {
        public T? Data { get; set; }
    }
}