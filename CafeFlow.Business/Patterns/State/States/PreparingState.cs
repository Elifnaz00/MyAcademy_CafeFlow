using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.State.States
{
    public class PreparingState : IOrderState
    {
        public OrderStatus Status => OrderStatus.Preparing;

        public IReadOnlyCollection<OrderStatus>
            GetAllowedNextStatuses()
        {
            return new[]
            {
                OrderStatus.Ready,
                OrderStatus.Cancelled
            };
        }

        public bool CanTransitionTo(OrderStatus nextStatus)
        {
            return GetAllowedNextStatuses().Contains(nextStatus);
        }
    }
}