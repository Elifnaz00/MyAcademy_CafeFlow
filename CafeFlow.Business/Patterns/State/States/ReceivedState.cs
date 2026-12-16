using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.State.States
{
    public class ReceivedState : IOrderState
    {
        public OrderStatus Status => OrderStatus.Received;

        public IReadOnlyCollection<OrderStatus>
            GetAllowedNextStatuses()
        {
            return new[]
            {
                OrderStatus.Preparing,
                OrderStatus.Cancelled
            };
        }

        public bool CanTransitionTo(OrderStatus nextStatus)
        {
            return GetAllowedNextStatuses().Contains(nextStatus);
        }
    }
}
