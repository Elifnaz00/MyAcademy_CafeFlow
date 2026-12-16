using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Context
{
    public class OrderValidationContext
    {
        public CreateOrderDto OrderRequest { get; }

        public CartDto Cart { get; }

        public int? ValidatedTableId { get; set; }

        public int? ValidatedTableNumber { get; set; }
        public CartDto? ValidatedCart { get; set; }

        public OrderValidationContext(
            CreateOrderDto orderRequest,
            CartDto cart)
        {
            OrderRequest = orderRequest;
            Cart = cart;
        }
    }
}
