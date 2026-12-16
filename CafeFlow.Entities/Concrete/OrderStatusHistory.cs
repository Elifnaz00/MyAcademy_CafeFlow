using CafeFlow.Entities.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class OrderStatusHistory : BaseEntity
    {
        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        public OrderStatus? OldStatus { get; set; }

        public OrderStatus NewStatus { get; set; }

        public string? Description { get; set; }

        public Guid? ChangedByUserId { get; set; }

        public AppUser? ChangedByUser { get; set; }
    }
}
