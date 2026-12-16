
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StyleBook.Models;

namespace StyleBook.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            string[] roles = { "Admin", "Customer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
                }
            }

            if (!await context.Services.AnyAsync())
            {
                context.Services.AddRange(
                    new Service
                    {
                        Name = "Classic Haircut",
                        Description = "A neat and stylish classic haircut.",
                        Price = 150m,
                        DurationMinutes = 30
                    },
                    new Service
                    {
                        Name = "Fade Haircut",
                        Description = "A modern fade haircut.",
                        Price = 180m,
                        DurationMinutes = 45
                    },
                    new Service
                    {
                        Name = "Beard Trim",
                        Description = "Professional beard shaping and trimming.",
                        Price = 100m,
                        DurationMinutes = 20
                    },
                    new Service
                    {
                        Name = "Hair Braiding",
                        Description = "Professional hair braiding service.",
                        Price = 350m,
                        DurationMinutes = 90
                    },
                    new Service
                    {
                        Name = "Hair Wash and Styling",
                        Description = "Hair washing and professional styling.",
                        Price = 200m,
                        DurationMinutes = 45
                    }
                );

                await context.SaveChangesAsync();
            }

            if (!await context.Stylists.AnyAsync())
            {
                context.Stylists.AddRange(
                    new Stylist
                    {
                        FullName = "James Smith",
                        Specialty = "Fade Specialist",
                        Biography = "Experienced barber specialising in modern fades."
                    },
                    new Stylist
                    {
                        FullName = "Sarah Johnson",
                        Specialty = "Hair Stylist",
                        Biography = "Professional stylist specialising in hair styling."
                    },
                    new Stylist
                    {
                        FullName = "Michael Brown",
                        Specialty = "Beard Specialist",
                        Biography = "Specialist in beard grooming and shaping."
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
