using CafeFlow.Entities.Concrete;
using Microsoft.AspNetCore.Identity;

namespace CafeFlow.Web.SeedData
{
    public static class IdentitySeed
    {
        public static async Task SeedAsync(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            IConfiguration configuration)
        {
            const string adminRole = "Admin";

            // 1. Admin rolünü oluştur

            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                var role = new AppRole
                {
                    Name = adminRole
                };

                var roleResult =
                    await roleManager.CreateAsync(role);

                EnsureSuccess(roleResult);
            }

            // 2. Yönetici bilgilerini oku

            var email = configuration["AdminSeed:Email"];

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException(
                    "AdminSeed:Email bilgisi bulunamadı.");
            }

            // 3. Yönetici kullanıcısını kontrol et

            var admin = await userManager
                .FindByEmailAsync(email);

            if (admin == null)
            {
                var password =
                    configuration["AdminSeed:Password"];

                if (string.IsNullOrWhiteSpace(password))
                {
                    throw new InvalidOperationException(
                        "AdminSeed:Password bilgisi bulunamadı.");
                }

                admin = new AppUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = "CafeFlow",
                    LastName = "Admin",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var userResult = await userManager
                    .CreateAsync(admin, password);

                EnsureSuccess(userResult);
            }

            // 4. Kullanıcıya Admin rolünü ata

            if (!await userManager
                .IsInRoleAsync(admin, adminRole))
            {
                var addToRoleResult = await userManager
                    .AddToRoleAsync(admin, adminRole);

                EnsureSuccess(addToRoleResult);
            }
        }

        private static void EnsureSuccess(
            IdentityResult result)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join(
                    " | ",
                    result.Errors.Select(x => x.Description));

                throw new InvalidOperationException(
                    $"Identity seed işlemi başarısız: {errors}");
            }
        }
    }
}