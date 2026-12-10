using Lab7.DAL.Data;
using Lab7.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Lab7.Services
{
    public static class DbInitializer
    {
        public static async Task Seed(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            await context.Database.MigrateAsync();

            if (!context.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("admin"));
            }

            if (!context.Users.Any())
            {
                var user = new ApplicationUser { Email = "user@mail.ru", UserName = "user@mail.ru" };
                await userManager.CreateAsync(user, "123456");

                var admin = new ApplicationUser { Email = "admin@mail.ru", UserName = "admin@mail.ru" };
                await userManager.CreateAsync(admin, "123456");

                admin = await userManager.FindByEmailAsync("admin@mail.ru");
                await userManager.AddToRoleAsync(admin!, "admin");
            }
        }
    }
}