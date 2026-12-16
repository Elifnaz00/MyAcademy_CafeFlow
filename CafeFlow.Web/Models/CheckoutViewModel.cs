using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.OrderDtos;

namespace CafeFlow.Web.Models
{
    public class CheckoutViewModel
    {
        public CartDto Cart { get; set; } = new();

        public CreateOrderDto OrderRequest { get; set; } = new();
    }
}
