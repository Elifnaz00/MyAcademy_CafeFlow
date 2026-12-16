using CafeFlow.DataAccess.Context;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.SeedData
{
    public static class ProductSeed
    {
        public static async Task SeedAsync(
            CafeFlowContext context)
        {
            var categories = await context.Categories
                .ToDictionaryAsync(x => x.Name, x => x.Id);

            var products = new List<Product>
            {
                // HOT COFFEES

                CreateProduct(
                    "Classic Cappuccino",
                    "Rich double espresso under a deep layer of velvety milk foam.",
                    145m,
                    "1572442388796-11668a67e53d",
                    categories["Hot Coffees"]
                ),

                CreateProduct(
                    "Vanilla Latte",
                    "Smooth espresso and steamed milk with Madagascar vanilla.",
                    160m,
                    "1509042239860-f550ce710b93",
                    categories["Hot Coffees"],
                    isPopular: true
                ),

                CreateProduct(
                    "Caramel Macchiato",
                    "Vanilla milk marked with espresso and a buttery caramel drizzle.",
                    170m,
                    "1485808191679-5f86510681a2",
                    categories["Hot Coffees"],
                    isPopular: true
                ),

                // ICED COFFEES

                CreateProduct(
                    "Iced Spanish Latte",
                    "Espresso over ice with creamy condensed milk sweetness.",
                    175m,
                    "1461023058943-07fcbe16d735",
                    categories["Iced Coffees"],
                    isPopular: true
                ),

                CreateProduct(
                    "Iced Mocha",
                    "Double espresso, Belgian chocolate and cold milk over ice.",
                    180m,
                    "1517701604599-bb29b565090c",
                    categories["Iced Coffees"]
                ),

                CreateProduct(
                    "Cold Brew",
                    "Slow-steeped for 18 hours. Smooth, bold and naturally sweet.",
                    155m,
                    "1534778101976-62847782c213",
                    categories["Iced Coffees"]
                ),

                // SIGNATURE DRINKS

                CreateProduct(
                    "Strawberry Cloud Latte",
                    "Fresh strawberry milk, espresso and a cloud of pink cold foam.",
                    205m,
                    "1572490122747-3968b75cc699",
                    categories["Signature Drinks"],
                    isFeatured: true,
                    isPopular: true
                ),

                CreateProduct(
                    "Rose Matcha",
                    "Ceremonial matcha with a delicate rose syrup and oat milk.",
                    210m,
                    "1515823064-d6e0c04616a7",
                    categories["Signature Drinks"],
                    isFeatured: true
                ),

                CreateProduct(
                    "Pink Berry Frappe",
                    "Blended raspberry, strawberry and vanilla cream with whipped top.",
                    215m,
                    "1553530666-ba11a7da3888",
                    categories["Signature Drinks"],
                    isPopular: true
                ),

                // CAKES & DESSERTS

                CreateProduct(
                    "Pink Velvet Cake",
                    "Rose-tinted sponge layered with vanilla cream cheese frosting.",
                    225m,
                    "1578985545062-69928b1d9587",
                    categories["Cakes & Desserts"],
                    isFeatured: true
                ),

                CreateProduct(
                    "Lotus Cheesecake",
                    "Baked cheesecake on a Biscoff crumb with caramel drizzle.",
                    245m,
                    "1533134242443-d4fd215305ad",
                    categories["Cakes & Desserts"],
                    isPopular: true
                ),

                CreateProduct(
                    "Strawberry Shortcake",
                    "Light chiffon, fresh strawberries and whipped mascarpone.",
                    230m,
                    "1565958011703-44f9829ba187",
                    categories["Cakes & Desserts"]
                ),

                CreateProduct(
                    "Raspberry Macarons",
                    "Box of four almond macarons with tangy raspberry ganache.",
                    180m,
                    "1569864358642-9d1684040f43",
                    categories["Cakes & Desserts"]
                ),

                // BAKERY

                CreateProduct(
                    "Butter Croissant",
                    "Flaky, golden and laminated with French butter every morning.",
                    95m,
                    "1555507036-ab1f4038808a",
                    categories["Bakery"],
                    isPopular: true
                ),

                CreateProduct(
                    "Almond Croissant",
                    "Twice-baked with almond frangipane and toasted almond flakes.",
                    125m,
                    "1623334044303-241021148842",
                    categories["Bakery"]
                ),

                CreateProduct(
                    "Cinnamon Roll",
                    "Soft brioche swirl with cinnamon sugar and cream cheese glaze.",
                    115m,
                    "1509365465985-25d11c17e812",
                    categories["Bakery"]
                ),

                // SNACKS

                CreateProduct(
                    "Avocado Toast",
                    "Sourdough, smashed avocado, cherry tomatoes and chili flakes.",
                    235m,
                    "1541519227354-08fa5d50c44d",
                    categories["Snacks"],
                    isFeatured: true
                ),

                CreateProduct(
                    "Grilled Cheese Sandwich",
                    "Cheddar and mozzarella melted on buttery toasted brioche.",
                    210m,
                    "1528735602780-2552fd46c7af",
                    categories["Snacks"]
                ),

                CreateProduct(
                    "Turkey & Brie Panini",
                    "Smoked turkey, creamy brie and fig jam, pressed until golden.",
                    255m,
                    "1528736235302-52922df5c122",
                    categories["Snacks"]
                ),

                CreateProduct(
                    "Chicken Caesar Wrap",
                    "Grilled chicken, crisp romaine, parmesan and house Caesar dressing.",
                    245m,
                    "1626700051175-6818013e1d4f",
                    categories["Snacks"]
                )
            };

            foreach (var product in products)
            {
                var exists = await context.Products.AnyAsync(x =>
                    x.Name == product.Name &&
                    x.CategoryId == product.CategoryId);

                if (!exists)
                {
                    context.Products.Add(product);
                }
            }

            await context.SaveChangesAsync();
        }

        private static Product CreateProduct(
            string name,
            string description,
            decimal basePrice,
            string imageId,
            int categoryId,
            bool isFeatured = false,
            bool isPopular = false)
        {
            return new Product
            {
                Name = name,
                Description = description,
                BasePrice = basePrice,
                ImageUrl = $"https://images.unsplash.com/photo-{imageId}?auto=format&fit=crop&w=800&q=80",
                CategoryId = categoryId,
                IsActive = true,
                IsAvailable = true,
                IsFeatured = isFeatured,
                IsPopular = isPopular
            };
        }
    }
}