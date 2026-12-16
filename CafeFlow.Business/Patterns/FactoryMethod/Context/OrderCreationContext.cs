using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.FactoryMethod.Context
{
    public class OrderCreationContext
    {
        public CreateOrderDto OrderRequest { get; }

        public CartDto ValidatedCart { get; }

        public string OrderNumber { get; }

        public int? CustomerId { get; }

        public int? ValidatedTableId { get; }

        public OrderCreationContext(
            CreateOrderDto orderRequest,
            CartDto validatedCart,
            string orderNumber,
            int? customerId,
            int? validatedTableId)
        {
            OrderRequest = orderRequest;
            ValidatedCart = validatedCart;
            OrderNumber = orderNumber;
            CustomerId = customerId;
            ValidatedTableId = validatedTableId;
        }
    }
}
