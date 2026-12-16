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
    public class DineInOrderFactory : OrderFactory
    {
        public override OrderType OrderType => OrderType.DineIn;

        public override Order CreateOrder(
            OrderCreationContext context)
        {
            var order = CreateBaseOrder(context);

            order.TableId = context.ValidatedTableId;

            order.DeliveryAddress = null;

            order.PickupTime = null;

            return order;
        }
    }
}
