using CafeFlow.Entities.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class OrderDetailOption : BaseEntity
    {
        public int OrderDetailId { get; set; }

        public OrderDetail OrderDetail { get; set; } = null!;

        public int ProductOptionId { get; set; }

        public ProductOption ProductOption { get; set; } = null!;

        public string OptionName { get; set; } = null!;

        public ProductOptionType OptionType { get; set; }

        public decimal AdditionalPrice { get; set; }
    }
}
