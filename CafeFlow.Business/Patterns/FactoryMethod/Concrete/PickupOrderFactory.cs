using CafeFlow.Business.Patterns.FactoryMethod.Abstract;
using CafeFlow.Business.Patterns.FactoryMethod.Context;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.FactoryMethod.Concrete
{
    public class PickupOrderFactory : OrderFactory
    {
        public override OrderType OrderType => OrderType.Pickup;

        public override Order CreateOrder(
            OrderCreationContext context)
        {
            var order = CreateBaseOrder(context);

            order.PickupTime = context.OrderRequest.PickupTime;

            order.DeliveryAddress = null;

            order.TableId = null;

            return order;
        }
    }
}
