using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.State.Abstract
{
    public interface IOrderState
    {
        OrderStatus Status { get; }

        IReadOnlyCollection<OrderStatus> GetAllowedNextStatuses();

        bool CanTransitionTo(OrderStatus nextStatus);
    }
}
