namespace CafeFlow.Dto.OrderDtos
{
    public class UpdateOrderStatusDto
    {
        public int OrderId { get; set; }

        public int NewStatus { get; set; }

        public string? Description { get; set; }
    }
}