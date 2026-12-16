using CafeFlow.Dto.ProductSizeDtos;
using CafeFlow.Dto.ProductOptionDtos;

namespace CafeFlow.Dto.ProductDtos
{
    public class ProductDetailDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public decimal BasePrice { get; set; }   //başlangıç fiyatı- temel fiyat



        public int DefaultSizeId { get; set; } //varsayılan boyut
        public decimal DefaultSizePrice { get; set; } //varsayılan boyutla beraber ürünün baslangıc fiyatı




        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;

        public bool IsAvailable { get; set; }

       

        public List<ProductSizeDto> Sizes { get; set; } //Ürüne ait aktif boyut seçenekleri.
            = new();

        public List<ProductOptionGroupDto> OptionGroups  //Ekstra shot, süt, şurup ve topping seçenekleri
        { get; set; } = new();
    }
}