namespace CafeFlow.Dto.ProductSizeDtos
{
    public class ProductSizeDto
    {
        public int Id { get; set; }

        public int SizeType { get; set; }

        public string SizeName { get; set; } = null!;  //Enum değerinin kullanıcıya gösterilecek metin karşılığı.

        public decimal AdditionalPrice { get; set; }

        public decimal TotalPrice { get; set; }  //Ürünün temel fiyatı + boyut fiyat farkı.

        public bool IsDefault { get; set; }
    }
}