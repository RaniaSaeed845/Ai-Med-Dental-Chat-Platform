using EduBot.Domain.Entities;
using EduBot.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Utils
{
    public static class ApplicationDbSeeder
    {
        public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<int>> roleManager, ApplicationDbContext context)
        {
            // Ensure a Faculty exists
            var faculty = await context.Faculties.FirstOrDefaultAsync();
            if (faculty == null)
            {
                faculty = new Faculty { Name = "Faculty of Engineering" };
                context.Faculties.Add(faculty);
                await context.SaveChangesAsync();
            }

            // Ensure Admin role exists
            if (!await roleManager.RoleExistsAsync("ADMIN"))
            {
                await roleManager.CreateAsync(new IdentityRole<int>("ADMIN"));
            }

            // Create Admin user
            var email = "admin@gmail.com";
            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    FullName = "Admin",
                    UserName = "admin@gmail.com",
                    Email = email,
                    EmailConfirmed = true,
                };

                var result = await userManager.CreateAsync(admin, "Admin.123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "ADMIN");
                }
            }
        }
    }


}
