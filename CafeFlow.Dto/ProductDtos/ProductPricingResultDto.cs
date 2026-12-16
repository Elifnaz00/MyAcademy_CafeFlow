using CafeFlow.Dto.CartDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Dto.ProductDtos
{
    public class ProductPricingResultDto //ürün fiyatlandırma sonuc dto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public string CustomizedDescription { get; set; } = null!;

        public int ProductSizeId { get; set; }

        public int SizeType { get; set; }

        public string SizeName { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal BasePrice { get; set; }

        public decimal SizeAdditionalPrice { get; set; }

        public decimal OptionsTotalPrice { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal { get; set; }

        public List<CartItemOptionDto> Options { get; set; } = new();
    }
}
