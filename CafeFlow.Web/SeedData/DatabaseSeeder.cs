using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.SeedData;
using CafeFlow.Entities.Concrete;
using Microsoft.AspNetCore.Identity;

namespace CafeFlow.Web.SeedData
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider)
        {
            await using var scope =
                serviceProvider.CreateAsyncScope();

            var services = scope.ServiceProvider;

            var context = services
                .GetRequiredService<CafeFlowContext>();

            var userManager = services
                .GetRequiredService<UserManager<AppUser>>();

            var roleManager = services
                .GetRequiredService<RoleManager<AppRole>>();

            var configuration = services
                .GetRequiredService<IConfiguration>();

            var logger = services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(nameof(DatabaseSeeder));

            try
            {
                logger.LogInformation(
                    "CafeFlow seed işlemleri başlatıldı.");

                await using (var transaction =
                    await context.Database.BeginTransactionAsync())
                {
                    await CategorySeed.SeedAsync(context);

                    await ProductSeed.SeedAsync(context);

                    await ProductSizeSeed.SeedAsync(context);

                    await ProductOptionSeed.SeedAsync(context);

                    await TableSeed.SeedAsync(context);

                    await IdentitySeed.SeedAsync(
                        userManager,
                        roleManager,
                        configuration);

                    await transaction.CommitAsync();
                }

                logger.LogInformation(
                    "CafeFlow seed işlemleri başarıyla tamamlandı.");
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "CafeFlow seed işlemleri sırasında hata oluştu.");

                throw;
            }
        }
    }
}