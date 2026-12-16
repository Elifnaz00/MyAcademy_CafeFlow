using CafeFlow.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public Guid? AppUserId { get; set; } //AppUserId alanını nullable. Böylece üyelik oluşturmadan da sipariş verilebilecek.

        public AppUser? AppUser { get; set; }

        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
