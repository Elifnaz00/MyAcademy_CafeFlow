using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.State.States
{
    public class ReadyState : IOrderState
    {
        public OrderStatus Status => OrderStatus.Ready;

        public IReadOnlyCollection<OrderStatus>
            GetAllowedNextStatuses()
        {
            return new[]
            {
                OrderStatus.Delivered
            };
        }

        public bool CanTransitionTo(OrderStatus nextStatus)
        {
            return GetAllowedNextStatuses().Contains(nextStatus);
        }
    }
}