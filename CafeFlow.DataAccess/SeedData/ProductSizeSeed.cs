using CafeFlow.DataAccess.Context;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.SeedData
{
    public static class ProductSizeSeed
    {
        public static async Task SeedAsync(
            CafeFlowContext context)
        {
            var products = await context.Products
                .Include(x => x.Category)
                .ToListAsync();

            var drinkCategories = new HashSet<string>
            {
                "Hot Coffees",
                "Iced Coffees",
                "Signature Drinks",
                "Tea & Infusions"
            };

            var productSizes = new List<ProductSize>();

            foreach (var product in products)
            {
                if (drinkCategories.Contains(
                    product.Category.Name))
                {
                    productSizes.Add(
                        CreateSize(
                            product.Id,
                            ProductSizeType.Small,
                            0m
                        ));

                    productSizes.Add(
                        CreateSize(
                            product.Id,
                            ProductSizeType.Medium,
                            20m,
                            isDefault: true
                        ));

                    productSizes.Add(
                        CreateSize(
                            product.Id,
                            ProductSizeType.Large,
                            40m
                        ));
                }
                else
                {
                    productSizes.Add(
                        CreateSize(
                            product.Id,
                            ProductSizeType.Standard,
                            0m,
                            isDefault: true
                        ));
                }
            }

            foreach (var productSize in productSizes)
            {
                var exists = await context.ProductSizes
                    .AnyAsync(x =>
                        x.ProductId == productSize.ProductId &&
                        x.SizeType == productSize.SizeType);

                if (!exists)
                {
                    var hasDefault = await context.ProductSizes
                        .AnyAsync(x =>
                            x.ProductId == productSize.ProductId &&
                            x.IsDefault &&
                            x.IsActive);

                    if (hasDefault)
                    {
                        productSize.IsDefault = false;
                    }

                    context.ProductSizes.Add(productSize);
                }
            }

            await context.SaveChangesAsync();
        }

        private static ProductSize CreateSize(
            int productId,
            ProductSizeType sizeType,
            decimal additionalPrice,
            bool isDefault = false)
        {
            return new ProductSize
            {
                ProductId = productId,
                SizeType = sizeType,
                AdditionalPrice = additionalPrice,
                IsDefault = isDefault,
                IsActive = true
            };
        }
    }
}