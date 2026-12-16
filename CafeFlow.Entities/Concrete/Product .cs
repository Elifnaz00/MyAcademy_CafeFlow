using CafeFlow.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; } = true; //Menüde oluş durumu false=> menüden kaldırılmış

        public bool IsAvailable { get; set; } = true; //Geçici olarak tükenen ürün durumu  false=> menüden kaldırılmaz, sipariş verme kapatılır

        public bool IsFeatured { get; set; }

        public bool IsPopular { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<ProductSize> ProductSizes { get; set; }
            = new List<ProductSize>();

        public ICollection<ProductOption> ProductOptions { get; set; }
            = new List<ProductOption>();
    }


    /* Örneğin cheesecake bugün tükenmiş olabilir. Ürün menüde görünmeye devam eder ancak müşteri sipariş veremez.

Bu kontrolü ileride Chain of Responsibility Pattern içerisindeki ProductAvailabilityHandler sınıfımız yapacak.


    */
}
