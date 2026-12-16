using CafeFlow.Entities.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class OrderDetail : BaseEntity
    {
        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public int ProductSizeId { get; set; }

        public ProductSize ProductSize { get; set; } = null!;

        public string ProductName { get; set; } = null!;

        public ProductSizeType SizeType { get; set; }

        public int Quantity { get; set; }

        public decimal BasePrice { get; set; } /* Müşteri bugün 100 TL'ye Latte sipariş etti. Yarın yönetici ürünün fiyatını 150 TL yaptı.

        Geçmiş siparişin fiyatı da 150 TL olarak mı görünmeli? Hayır. */

        public decimal SizeAdditionalPrice { get; set; }

        public decimal OptionsTotalPrice { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal { get; set; }

        public string? Note { get; set; }

        public ICollection<OrderDetailOption> OrderDetailOptions
        { get; set; } = new List<OrderDetailOption>();
    }
}
