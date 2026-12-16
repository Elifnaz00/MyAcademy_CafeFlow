using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.State.States
{
    public class DeliveredState : IOrderState
    {
        public OrderStatus Status => OrderStatus.Delivered;

        public IReadOnlyCollection<OrderStatus>
            GetAllowedNextStatuses()
        {
            return Array.Empty<OrderStatus>();
        }

        public bool CanTransitionTo(OrderStatus nextStatus)
        {
            return false;
        }
    }
}