using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers;
using CafeFlow.Dto.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Concrate
{
    public class OrderValidationChain : IOrderValidationChain
    {
        private readonly IOrderValidationHandler _firstHandler;

        public OrderValidationChain(
            CartValidationHandler cartHandler,
            ProductValidationHandler productHandler,
            OrderTypeValidationHandler orderTypeHandler,
            CustomerValidationHandler customerHandler,
            DeliveryAddressValidationHandler addressHandler,
            TableValidationHandler tableHandler,
            PriceValidationHandler priceHandler)
        {
            cartHandler
                .SetNext(productHandler)
                .SetNext(orderTypeHandler)
                .SetNext(customerHandler)
                .SetNext(addressHandler)
                .SetNext(tableHandler)
                .SetNext(priceHandler);

            _firstHandler = cartHandler;
        }

        public async Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            return await _firstHandler.HandleAsync(context);
        }
    }
    }
