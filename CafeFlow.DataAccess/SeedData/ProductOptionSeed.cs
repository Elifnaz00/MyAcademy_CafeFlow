using CafeFlow.DataAccess.Context;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.SeedData
{
    public static class ProductOptionSeed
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
                "Signature Drinks"
            };

            var productOptions = new List<ProductOption>();

            foreach (var product in products)
            {
                if (!drinkCategories.Contains(
                    product.Category.Name))
                {
                    continue;
                }

                // EXTRA SHOT

                if (product.Name != "Rose Matcha" &&
                    product.Name != "Pink Berry Frappe")
                {
                    productOptions.Add(
                        CreateOption(
                            product.Id,
                            "Extra Espresso Shot",
                            ProductOptionType.ExtraShot,
                            20m
                        ));
                }

                // MILK OPTIONS

                productOptions.AddRange(new[]
                {
                    CreateOption(
                        product.Id,
                        "Regular Milk",
                        ProductOptionType.Milk,
                        0m
                    ),

                    CreateOption(
                        product.Id,
                        "Almond Milk",
                        ProductOptionType.Milk,
                        25m
                    ),

                    CreateOption(
                        product.Id,
                        "Oat Milk",
                        ProductOptionType.Milk,
                        25m
                    ),

                    CreateOption(
                        product.Id,
                        "Lactose-Free Milk",
                        ProductOptionType.Milk,
                        15m
                    )
                });

                // SYRUP OPTIONS

                productOptions.AddRange(new[]
                {
                    CreateOption(
                        product.Id,
                        "Vanilla Syrup",
                        ProductOptionType.Syrup,
                        15m
                    ),

                    CreateOption(
                        product.Id,
                        "Caramel Syrup",
                        ProductOptionType.Syrup,
                        15m
                    ),

                    CreateOption(
                        product.Id,
                        "Hazelnut Syrup",
                        ProductOptionType.Syrup,
                        15m
                    )
                });

                // TOPPING OPTIONS

                productOptions.AddRange(new[]
                {
                    CreateOption(
                        product.Id,
                        "Whipped Cream",
                        ProductOptionType.Topping,
                        10m
                    ),

                    CreateOption(
                        product.Id,
                        "Chocolate Sauce",
                        ProductOptionType.Topping,
                        15m
                    ),

                    CreateOption(
                        product.Id,
                        "Caramel Sauce",
                        ProductOptionType.Topping,
                        15m
                    )
                });
            }

            foreach (var option in productOptions)
            {
                var exists = await context.ProductOptions
                    .AnyAsync(x =>
                        x.ProductId == option.ProductId &&
                        x.OptionType == option.OptionType &&
                        x.Name == option.Name);

                if (!exists)
                {
                    context.ProductOptions.Add(option);
                }
            }

            await context.SaveChangesAsync();
        }

        private static ProductOption CreateOption(
            int productId,
            string name,
            ProductOptionType optionType,
            decimal additionalPrice)
        {
            return new ProductOption
            {
                ProductId = productId,
                Name = name,
                OptionType = optionType,
                AdditionalPrice = additionalPrice,
                IsActive = true
            };
        }
    }
}