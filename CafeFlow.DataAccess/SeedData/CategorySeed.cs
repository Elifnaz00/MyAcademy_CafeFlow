using CafeFlow.DataAccess.Context;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.SeedData
{
    public static class CategorySeed
    {
        public static async Task SeedAsync(
            CafeFlowContext context)
        {
            var categories = new List<Category>
            {
                new Category
                {
                    Name = "Hot Coffees",
                    Description = "Velvety lattes, bold espressos and comforting signature brews.",
                    Icon = "bi-cup-hot",
                    ImageUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93",
                    DisplayOrder = 1,
                    IsActive = true
                },
                new Category
                {
                    Name = "Iced Coffees",
                    Description = "Chilled espresso drinks and slow-steeped cold brew over ice.",
                    Icon = "bi-cup-straw",
                    ImageUrl = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735",
                    DisplayOrder = 2,
                    IsActive = true
                },
                new Category
                {
                    Name = "Signature Drinks",
                    Description = "Our pink house favorites: strawberry, rose and berry creations.",
                    Icon = "bi-stars",
                    ImageUrl = "https://images.unsplash.com/photo-1572490122747-3968b75cc699",
                    DisplayOrder = 3,
                    IsActive = true
                },
                new Category
                {
                    Name = "Cakes & Desserts",
                    Description = "Cakes, cheesecakes and macarons baked fresh every morning.",
                    Icon = "bi-cake2",
                    ImageUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587",
                    DisplayOrder = 4,
                    IsActive = true
                },
                new Category
                {
                    Name = "Bakery",
                    Description = "Buttery croissants, cinnamon rolls and morning pastries.",
                    Icon = "bi-basket",
                    ImageUrl = "https://images.unsplash.com/photo-1555507036-ab1f4038808a",
                    DisplayOrder = 5,
                    IsActive = true
                },
                new Category
                {
                    Name = "Snacks",
                    Description = "Toasts, sandwiches and light bites to enjoy any time of day.",
                    Icon = "bi-egg-fried",
                    ImageUrl = "https://images.unsplash.com/photo-1541519227354-08fa5d50c44d",
                    DisplayOrder = 6,
                    IsActive = true
                },
                new Category
                {
                    Name = "Tea & Infusions",
                    Description = "Loose-leaf teas, herbal infusions and matcha alternatives.",
                    Icon = "bi-cup",
                    ImageUrl = "https://images.unsplash.com/photo-1544787219-7f47ccb76574",
                    DisplayOrder = 7,
                    IsActive = true
                },
                new Category
                {
                    Name = "Seasonal Specials",
                    Description = "Limited-time drinks and treats inspired by the season.",
                    Icon = "bi-flower1",
                    ImageUrl = "https://images.unsplash.com/photo-1512568400610-62da28bc8a13",
                    DisplayOrder = 8,
                    IsActive = false
                }
            };

            foreach (var category in categories)
            {
                var exists = await context.Categories
                    .AnyAsync(x => x.Name == category.Name);

                if (!exists)
                {
                    context.Categories.Add(category);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}