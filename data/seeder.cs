using Microsoft.AspNetCore.Identity;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
    await using var scope = services.CreateAsyncScope();

    var context = scope.ServiceProvider
        .GetRequiredService<backendDB>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<User>>();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    const string adminRole = "Admin";

    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        await roleManager.CreateAsync(new IdentityRole(adminRole));
    }
    
    var adminUser = await userManager.FindByEmailAsync("admin@gmail.com");
    if (adminUser is null)
    {
        adminUser = new User
        {
            UserName = "admin@gmail.com",
            Email = "admin@gmail.com",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(
            adminUser,
            "Admin123!");
    }

    if (!await userManager.IsInRoleAsync(adminUser, adminRole))
    {
        await userManager.AddToRoleAsync(
            adminUser,
            adminRole);
    }
 }
}
