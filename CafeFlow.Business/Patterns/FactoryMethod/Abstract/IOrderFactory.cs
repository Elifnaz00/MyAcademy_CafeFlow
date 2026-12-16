using CafeFlow.Business.Patterns.FactoryMethod.Context;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.FactoryMethod.Abstract
{
    public interface IOrderFactory
    {
        OrderType OrderType { get; }

        Order CreateOrder(OrderCreationContext context);
    }
}