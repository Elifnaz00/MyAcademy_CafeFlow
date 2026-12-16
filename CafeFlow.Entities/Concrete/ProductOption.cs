using CafeFlow.Entities.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class ProductOption : BaseEntity
    {
        public string Name { get; set; } = null!;

        public ProductOptionType OptionType { get; set; }

        public decimal AdditionalPrice { get; set; }

        public bool IsActive { get; set; } = true;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;
    }

    /* 
     * İleride Decorator Pattern sayesinde temel ürün nesnesini değiştirmeden, onu başka nesnelerle sarmalayarak yeni fiyatlandırma davranışları kazandıracağız. 
     * */
}
