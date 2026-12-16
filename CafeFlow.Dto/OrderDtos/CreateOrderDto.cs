using CafeFlow.Dto.CustomerDtos;

namespace CafeFlow.Dto.OrderDtos
{
    public class CreateOrderDto
    {
        public int OrderType { get; set; }

        public CreateCustomerDto? Customer { get; set; }

        public string? DeliveryAddress { get; set; }

        public DateTime? PickupTime { get; set; }

        public string? QrCode { get; set; }

        public string? Note { get; set; }
    }
}