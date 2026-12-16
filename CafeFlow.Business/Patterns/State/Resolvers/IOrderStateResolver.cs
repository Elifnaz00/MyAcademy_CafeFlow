using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.State.Resolvers
{
    public interface IOrderStateResolver
    {
        IOrderState Resolve(OrderStatus status);
    }
}