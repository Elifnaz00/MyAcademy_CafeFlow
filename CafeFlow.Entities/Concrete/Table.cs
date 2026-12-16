using CafeFlow.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class Table : BaseEntity
    {
        public int TableNumber { get; set; }

        public string QrCode { get; set; } = null!;

        public int Capacity { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
