using Microsoft.AspNetCore.Identity;

namespace MovieCatalog.Data;

public static class IdentityInitializer
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, ILogger logger)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roles.RoleExistsAsync(role))
                Ensure(await roles.CreateAsync(new IdentityRole(role)), "Створення ролі");
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Для створення першого адміністратора налаштуйте Admin:Email та Admin:Password.");
            return;
        }
        var existing = await users.FindByEmailAsync(email);
        if (existing is not null)
        {
            if (!await users.IsInRoleAsync(existing, "Admin"))
                throw new InvalidOperationException("Адреса адміністратора вже належить іншому користувачу.");
            return;
        }
        var admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        Ensure(await users.CreateAsync(admin, password), "Створення адміністратора");
        var added = await users.AddToRoleAsync(admin, "Admin");
        if (!added.Succeeded) await users.DeleteAsync(admin);
        Ensure(added, "Призначення ролі адміністратора");
    }
    private static void Ensure(IdentityResult result, string action)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(action + ": " + string.Join("; ", result.Errors.Select(e => e.Code)));
    }
}
