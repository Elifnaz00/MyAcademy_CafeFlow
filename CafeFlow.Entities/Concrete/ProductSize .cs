using CafeFlow.Entities.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class ProductSize : BaseEntity
    {
        public ProductSizeType SizeType { get; set; }

        public decimal AdditionalPrice { get; set; } //temel fiyata eklenecek fiyat

        public bool IsDefault { get; set; }

        public bool IsActive { get; set; } = true;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;
    }

    /*IsDefault sayesinde ürün detay sayfası ilk açıldığında hangi boyutun seçili geleceğini belirleyebileceğiz. Bir ürün için yalnızca bir aktif varsayılan boyut bulunmasını da ileride güvence altına alacağız.
     * */
}
