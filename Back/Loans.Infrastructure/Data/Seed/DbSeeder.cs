namespace Loans.Infrastructure.Data.Seed;

using Loans.Application.Interfaces.Auth;
using Loans.Domain.Entities;
using Loans.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync())
        {
            var adminPassword = passwordHasher.Hash("123");
            var userPassword = passwordHasher.Hash("123");

            var admin = User.Create("admin@test.com", adminPassword, "Administrador", UserRole.Admin);
            var user = User.Create("user@test.com", userPassword, "Usuario", UserRole.User);

            await context.Users.AddRangeAsync(admin, user);
            await context.SaveChangesAsync();
        }
    }
}

