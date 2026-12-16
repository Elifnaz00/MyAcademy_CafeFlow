using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.State.Resolvers
{
    public class OrderStateResolver : IOrderStateResolver
    {
        private readonly IEnumerable<IOrderState> _states;

        public OrderStateResolver(
            IEnumerable<IOrderState> states)
        {
            _states = states;
        }

        public IOrderState Resolve(OrderStatus status)
        {
            return _states.FirstOrDefault(x => x.Status == status)
                ?? throw new InvalidOperationException(
                    $"{status} için State bulunamadı.");
        }
    }
}