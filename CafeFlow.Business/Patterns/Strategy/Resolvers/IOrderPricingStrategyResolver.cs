using CafeFlow.Business.Patterns.Strategy.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.Strategy.Resolvers
{
    public interface IOrderPricingStrategyResolver
    {
        IOrderPricingStrategy Resolve(OrderType orderType); //Resolve() metodu sipariş türünü parametre olarak alacak ve ilgili Strategy nesnesini döndürecek.
    }
}